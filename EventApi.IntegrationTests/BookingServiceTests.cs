using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using Xunit;

namespace EventApi.IntegrationTests;

[Collection("Database")]
public class BookingServiceTests(DatabaseHelper helper)
{
    private readonly ServiceHelper _serviceHelper = new(helper);

    /// <summary>
    /// Проверяет создание бронирования для существующего мероприятия.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldCreatePendingBooking_ForExistingEvent()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();

        // Act
        await using var actContext = helper.CreateContext();
        var booking = await ServiceHelper.CreateBookingService(actContext).CreateBookingAsync(eventItem.Id);

        // Assert
        Assert.NotEqual(Guid.Empty, booking.Id);
        Assert.Equal(eventItem.Id, booking.EventId);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Null(booking.ProcessedAt);

        var loaded = await _serviceHelper.GetBookingAsync(booking.Id);
        Assert.NotNull(loaded);
        Assert.Equal(BookingStatus.Pending, loaded.Status);
    }

    /// <summary>
    /// Проверяет, что у созданных бронирований для одного мероприятия уникальные Id и лимит исчерпан.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldCreateUniqueIds_ForMultipleBookings()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(2);

        // Act
        var booking1 = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var booking2 = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var bookingsCount = await _serviceHelper.CountBookingsAsync(eventItem.Id);
        Assert.NotEqual(booking1.Id, booking2.Id);
        Assert.Equal(eventItem.TotalSeats - 2, availableSeats);
        Assert.Equal(eventItem.TotalSeats, bookingsCount);
    }

    /// <summary>
    /// Проверяет, что бронирование при отсутствии мест выбрасывает NoAvailableSeatsException.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowNoAvailableSeatsException_WhenCapacityReached()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(1);
        await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);

        // Act
        await using var actContext = helper.CreateContext();

        // Assert
        await Assert.ThrowsAsync<NoAvailableSeatsException>(
            () => ServiceHelper.CreateBookingService(actContext).CreateBookingAsync(eventItem.Id)
        );
        availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);
    }

    /// <summary>
    /// Проверяет защиту от овербукинга при конкурентном создании.
    /// Из 20 запросов на событие с n местами успешно выполняются n,
    /// остальные завершаются NoAvailableSeatsException.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public async Task CreateBooking_ShouldPreventOverbooking_WhenRequestsAreConcurrent(int totalSeats)
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(totalSeats);

        // Act
        var bookings = await _serviceHelper.CreateBookingsConcurrentlyAsync(eventItem.Id, 20);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var bookingsCount = await _serviceHelper.CountBookingsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, bookings.Count);
        Assert.Equal(eventItem.TotalSeats, bookings.DistinctBy(b => b.Id).Count());
        Assert.Equal(eventItem.TotalSeats - bookings.Count, availableSeats);
        Assert.Equal(eventItem.TotalSeats, bookingsCount);
    }

    /// <summary>
    /// Проверяет, что при конкурентном создании все записи создаются с уникальным Id.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldGenerateUniqueIds_WhenRequestsAreConcurrent()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();

        // Act
        var bookings = await _serviceHelper.CreateBookingsConcurrentlyAsync(eventItem.Id, 10);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, bookings.Count);
        Assert.Equal(eventItem.TotalSeats, bookings.DistinctBy(b => b.Id).Count());
        Assert.Equal(eventItem.TotalSeats - bookings.Count, availableSeats);
    }

    /// <summary>
    /// Проверяет, что при отмене бронирования количество доступных мест
    /// восстанавливается и можно снова создать новую бронь.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldSucceed_AfterPreviousBookingIsRejected()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(1);

        var rejectedBooking = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);

        await _serviceHelper.RejectBookingAsync(rejectedBooking.Id);
        availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, availableSeats);

        // Act
        var newBooking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Assert
        availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var bookingsCount = await _serviceHelper.CountBookingsAsync(eventItem.Id);
        Assert.NotEqual(rejectedBooking.Id, newBooking.Id);
        Assert.Equal(BookingStatus.Pending, newBooking.Status);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);
        Assert.Equal(eventItem.TotalSeats + 1, bookingsCount);
    }
}
