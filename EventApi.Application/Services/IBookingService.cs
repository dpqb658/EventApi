using EventApi.Domain.Entities;

namespace EventApi.Application.Services;

/// <summary>
/// Интерфейс для управления бронированиями.
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Метод создаёт бронь для мероприятия и резервирует место.
    /// </summary>
    /// <param name="eventId">Уникальный идентификатор мероприятия.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Booking> CreateBookingAsync(Guid eventId, CancellationToken ct = default);

    /// <summary>
    /// Метод возвращает бронь по идентификатору.
    /// </summary>
    /// <param name="bookingId">Уникальный идентификатор.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Booking> GetBookingByIdAsync(Guid bookingId, CancellationToken ct = default);
}
