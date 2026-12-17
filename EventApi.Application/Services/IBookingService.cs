using EventApi.Domain.Entities;

namespace EventApi.Application.Services;

/// <summary>
/// Интерфейс для управления бронированиями.
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Метод создаёт бронь для пользователя на мероприятие и резервирует место.
    /// </summary>
    /// <param name="eventId">Уникальный идентификатор мероприятия.</param>
    /// <param name="userId">Уникальный идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Booking> CreateBookingAsync(Guid eventId, Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Метод отменяет бронь пользователя и возвращает место.
    /// </summary>
    /// <param name="bookingId">Уникальный идентификатор брони.</param>
    /// <param name="userId">Уникальный идентификатор пользователя.</param>
    /// <param name="role">Роль пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    Task CancelBookingAsync(Guid bookingId, Guid userId, UserRole role, CancellationToken ct = default);

    /// <summary>
    /// Метод возвращает бронь по идентификатору.
    /// </summary>
    /// <param name="bookingId">Уникальный идентификатор брони.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Booking> GetBookingByIdAsync(Guid bookingId, CancellationToken ct = default);
}
