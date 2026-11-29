using EventApi.Application.Abstractions;
using EventApi.Application.Constants;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EventApi.Application.Background;

/// <summary>
/// Сервис, параллельно обрабатывающий очередь бронирований в фоне.
/// </summary>
public class BookingProcessingService(ILogger<BookingProcessingService> logger, IServiceScopeFactory scopeFactory) : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan ProcessingDelay = TimeSpan.FromSeconds(2);

    private readonly ILogger<BookingProcessingService> _logger = logger;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    /// <summary>
    /// Максимальное число броней, обрабатываемых одновременно.
    /// </summary>
    public const int MaxConcurrentBookings = 8;
    private readonly SemaphoreSlim _processingSemaphore = new(MaxConcurrentBookings, MaxConcurrentBookings);

    /// <summary>
    /// Запускает сервис обработки очереди в фоне.
    /// </summary>
    /// <param name="stoppingToken">Токен отмены.</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(InfoMessages.BookingServiceStart);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                List<Guid> pendingBookings;
                using (var scope = _scopeFactory.CreateScope())
                {
                    var bookingRepository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();
                    pendingBookings = await bookingRepository.GetPendingBookingIdsAsync(stoppingToken);
                }

                var processedCount = 0;

                var tasks = pendingBookings.Select(async bookingId =>
                {
                    await ProcessBookingAsync(bookingId, stoppingToken);
                    Interlocked.Increment(ref processedCount);
                });

                await Task.WhenAll(tasks);

                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation(InfoMessages.BookingsProcessed, processedCount);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ErrorMessages.BookingProcessingServiceError);
            }

            try
            {
                await Task.Delay(PollingInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation(InfoMessages.BookingServiceStop);
    }

    /// <summary>
    /// Метод обрабатывает бронирование и меняет статус.
    /// </summary>
    /// <param name="bookingId">Идентификатор бронирования.</param>
    /// <param name="stoppingToken">Токен отмены.</param>
    private async Task ProcessBookingAsync(Guid bookingId, CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(ProcessingDelay, stoppingToken);

            await _processingSemaphore.WaitAsync(stoppingToken);
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var bookingRepository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();
                var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();

                var booking = await bookingRepository.GetByIdAsync(bookingId, stoppingToken);
                if (booking is null || booking.Status != BookingStatus.Pending)
                {
                    return;
                }

                var eventItem = await eventRepository.GetByIdAsync(booking.EventId, stoppingToken);
                if (eventItem is null)
                {
                    booking.Reject();
                    _logger.LogWarning(InfoMessages.BookingReject, booking.Id);
                }
                else
                {
                    booking.Confirm();
                    if (_logger.IsEnabled(LogLevel.Information))
                    {
                        _logger.LogInformation(InfoMessages.BookingConfirmed, booking.Id);
                    }
                }

                await bookingRepository.UpdateAsync(booking, stoppingToken);
                await bookingRepository.SaveChangesAsync(stoppingToken);
            }
            finally
            {
                _processingSemaphore.Release();
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        catch (Exception ex)
        {
            _logger.LogError(ex, ErrorMessages.ProcessBookingError, bookingId);
            await RejectBookingAsync(bookingId);
        }
    }

    /// <summary>
    /// Метод отклоняет бронирование и освобождает зарезервированное место.
    /// </summary>
    /// <param name="bookingId">Идентификатор бронирования.</param>
    private async Task RejectBookingAsync(Guid bookingId)
    {
        try
        {
            await _processingSemaphore.WaitAsync();
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var transactionManager = scope.ServiceProvider.GetRequiredService<ITransactionManager>();
                var bookingRepository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();
                var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();

                var booking = await bookingRepository.GetByIdAsync(bookingId);
                if (booking is null)
                {
                    return;
                }

                await transactionManager.BeginTransactionAsync();

                booking.Reject();
                await bookingRepository.UpdateAsync(booking);

                if (!await eventRepository.ReleaseSeatsAsync(booking.EventId))
                {
                    _logger.LogWarning(ErrorMessages.SeatReleaseError, booking.EventId);
                }

                await bookingRepository.SaveChangesAsync();
                await transactionManager.CommitAsync();
            }
            finally
            {
                _processingSemaphore.Release();
            }
        }
        catch (Exception rejectionError)
        {
            _logger.LogError(rejectionError, ErrorMessages.BookingRejectError, bookingId);
        }
    }
}
