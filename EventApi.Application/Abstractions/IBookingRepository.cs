using EventApi.Domain.Entities;

namespace EventApi.Application.Abstractions;

/// <summary>
/// Интерфейс репозитория для работы с бронированиями.
/// </summary>
public interface IBookingRepository
{
    /// <summary>
    /// Метод возвращает бронь по идентификатору.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Метод возвращает идентификаторы броней, ожидающих обработки.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task<List<Guid>> GetPendingBookingIdsAsync(CancellationToken ct = default);

    /// <summary>
    /// Метод возвращает бронь по Id с блокировкой до конца текущей транзакции.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Booking?> LockAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Метод возвращает число активных броней пользователя в статусах Pending и Confirmed.
    /// </summary>
    /// <param name="userId">Уникальный идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<int> CountActiveByUserAsync(Guid userId, CancellationToken ct = default);

    /// <summary>
    /// Метод добавляет бронирование.
    /// </summary>
    /// <param name="booking">Бронирование.</param>
    /// <param name="ct">Токен отмены.</param>
    Task AddAsync(Booking booking, CancellationToken ct = default);

    /// <summary>
    /// Метод обновляет бронирование.
    /// </summary>
    /// <param name="booking">Бронирование.</param>
    /// <param name="ct">Токен отмены.</param>
    Task UpdateAsync(Booking booking, CancellationToken ct = default);

    /// <summary>
    /// Метод сохраняет изменения в базе данных.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
