using EventApi.Application.Background;
using EventApi.Application.Services;
using EventApi.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace EventApi.Tests;

public class BookingProcessingServiceTests : IAsyncDisposable
{
    private readonly ServiceHelper _serviceHelper;
    private readonly BookingProcessingService _processingService;

    public BookingProcessingServiceTests()
    {
        _serviceHelper = ServiceHelper.Create();
        _processingService = new BookingProcessingService(
            NullLogger<BookingProcessingService>.Instance,
            _serviceHelper.GetService<IServiceScopeFactory>()
        );
    }

    /// <summary>
    /// Проверяет, что сервис обработки очереди бронирований работает.
    /// </summary>
    [Fact]
    public async Task ProcessPendingBooking_ShouldConfirmBooking_AndSetProcessedAt()
    {
        // Arrange
        var booking = await _serviceHelper.CreatePendingBookingAsync();

        // Act
        await _processingService.StartAsync(CancellationToken.None);

        try
        {
            var processed = await ServiceHelper.PollUntilAsync(
                () => _serviceHelper.GetBookingAsync(booking.Id),
                b => b is not null && b.Status != BookingStatus.Pending,
                TimeSpan.FromSeconds(10)
            );

            // Assert
            Assert.NotNull(processed);
            Assert.Equal(BookingStatus.Confirmed, processed!.Status);
            Assert.NotNull(processed.ProcessedAt);
        }
        finally
        {
            await _processingService.StopAsync(CancellationToken.None);
        }
    }

    /// <summary>
    /// Проверяет, что бронь отклоняется, если мероприятие отсутствует при обработке.
    /// </summary>
    [Fact]
    public async Task ProcessPendingBooking_ShouldRejectBooking_WhenEventIsMissing()
    {
        // Arrange
        var booking = await _serviceHelper.CreatePendingBookingAsync();

        using (var deleteScope = _serviceHelper.CreateScope())
        {
            var eventService = deleteScope.ServiceProvider.GetRequiredService<IEventService>();
            await eventService.DeleteAsync(booking.EventId);
        }

        // Act
        await _processingService.StartAsync(CancellationToken.None);

        try
        {
            var processed = await ServiceHelper.PollUntilAsync(
                () => _serviceHelper.GetBookingAsync(booking.Id),
                b => b is not null && b.Status != BookingStatus.Pending,
                TimeSpan.FromSeconds(10)
            );

            // Assert
            Assert.NotNull(processed);
            Assert.Equal(BookingStatus.Rejected, processed!.Status);
            Assert.NotNull(processed.ProcessedAt);
        }
        finally
        {
            await _processingService.StopAsync(CancellationToken.None);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceHelper.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
