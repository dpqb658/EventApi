using EventApi.Application.Abstractions;
using EventApi.Application.Services;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using EventApi.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EventApi.Tests;

public class BookingServiceTests : IAsyncDisposable
{
    private readonly ServiceHelper _serviceHelper;
    private readonly IEventService _eventService;
    private readonly IBookingService _bookingService;

    public BookingServiceTests()
    {
        _serviceHelper = ServiceHelper.Create();
        _eventService = _serviceHelper.GetService<IEventService>();
        _bookingService = _serviceHelper.GetService<IBookingService>();
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceHelper.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке создать бронь для несуществующего мероприятия.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowNotFoundException_WhenEventDoesNotExist()
    {
        // Act
        await Assert.ThrowsAsync<NotFoundException>(
            () => _bookingService.CreateBookingAsync(Guid.NewGuid(), Guid.NewGuid())
        );
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке создать бронь для удалённого мероприятия.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowNotFoundException_WhenEventWasDeleted()
    {
        // Arrange
        var eventItem = await _serviceHelper.CreateEventAsync(10);
        await _eventService.DeleteAsync(eventItem.Id);

        // Act
        await Assert.ThrowsAsync<NotFoundException>(
            () => _bookingService.CreateBookingAsync(eventItem.Id, Guid.NewGuid())
        );
    }

    /// <summary>
    /// Проверяет получение брони по Id.
    /// </summary>
    [Fact]
    public async Task GetBookingById_ShouldReturnExistingBooking()
    {
        // Arrange
        var created = await _serviceHelper.CreatePendingBookingAsync();

        // Act
        await using var readScope = _serviceHelper.CreateScope();
        var readBookingService = readScope.ServiceProvider.GetRequiredService<IBookingService>();
        var result = await readBookingService.GetBookingByIdAsync(created.Id);

        // Assert
        Assert.Equal(created.Id, result.Id);
        Assert.Equal(created.EventId, result.EventId);
        Assert.Equal(created.UserId, result.UserId);
        Assert.Equal(BookingStatus.Pending, result.Status);
    }

    /// <summary>
    /// Проверяет изменение статуса брони по Id.
    /// </summary>
    [Fact]
    public async Task GetBookingById_ShouldReflectStatusChange()
    {
        // Arrange
        var created = await _serviceHelper.CreatePendingBookingAsync();

        using (var scope = _serviceHelper.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var booking = await context.Bookings.SingleAsync(b => b.Id == created.Id);
            booking.Confirm();
            await context.SaveChangesAsync();
        }

        // Act
        await using var readScope = _serviceHelper.CreateScope();
        var readBookingService = readScope.ServiceProvider.GetRequiredService<IBookingService>();
        var result = await readBookingService.GetBookingByIdAsync(created.Id);

        // Assert
        Assert.Equal(BookingStatus.Confirmed, result.Status);
        Assert.NotNull(result.ProcessedAt);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке получить несуществующую бронь.
    /// </summary>
    [Fact]
    public async Task GetBookingById_ShouldThrowNotFoundException_WhenBookingDoesNotExist()
    {
        // Act
        await Assert.ThrowsAsync<NotFoundException>(() => _bookingService.GetBookingByIdAsync(Guid.NewGuid()));
    }

    /// <summary>
    /// Проверяет, что при подтверждении брони меняется статус и заполняется дата.
    /// </summary>
    [Fact]
    public void Booking_Confirm_ShouldSetStatusAndProcessedAt()
    {
        // Arrange
        var booking = Booking.Create(Guid.NewGuid(), Guid.NewGuid());

        // Act
        booking.Confirm();

        // Assert
        Assert.Equal(BookingStatus.Confirmed, booking.Status);
        Assert.NotNull(booking.ProcessedAt);
    }

    /// <summary>
    /// Проверяет, что при отмене брони меняется статус и заполняется дата.
    /// </summary>
    [Fact]
    public void Booking_Reject_ShouldSetStatusAndProcessedAt()
    {
        // Arrange
        var booking = Booking.Create(Guid.NewGuid(), Guid.NewGuid());

        // Act
        booking.Reject();

        // Assert
        Assert.Equal(BookingStatus.Rejected, booking.Status);
        Assert.NotNull(booking.ProcessedAt);
    }

    /// <summary>
    /// Проверяет, что при отмене брони меняется статус и заполняется дата.
    /// </summary>
    [Fact]
    public void Booking_Cancel_ShouldSetStatusAndProcessedAt()
    {
        // Arrange
        var booking = Booking.Create(Guid.NewGuid(), Guid.NewGuid());

        // Act
        booking.Cancel();

        // Assert
        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        Assert.NotNull(booking.ProcessedAt);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке создать бронь для мероприятия,
    /// которое начинается прямо сейчас.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowEventAlreadyStartedException_WhenEventStartsNow()
    {
        // Arrange
        await using var arrangeScope = _serviceHelper.CreateScope();
        var eventRepository = arrangeScope.ServiceProvider.GetRequiredService<IEventRepository>();
        var eventItem = Event.Create(
            "Заголовок",
            null,
            DateTime.UtcNow,
            DateTime.UtcNow.AddHours(1),
            10
        );
        await eventRepository.AddAsync(eventItem);
        await eventRepository.SaveChangesAsync();

        // Act
        var exception = await Assert.ThrowsAsync<EventAlreadyStartedException>(
            () => _bookingService.CreateBookingAsync(eventItem.Id, Guid.NewGuid())
        );

        // Assert
        Assert.Equal(string.Format(ErrorMessages.EventAlreadyStarted, eventItem.Id), exception.Message);
    }
}
