using EventApi.Application.DTOs;
using EventApi.Domain.Entities;

namespace EventApi.Application.Abstractions;

/// <summary>
/// Интерфейс репозитория для работы с мероприятиями.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Метод получает мероприятие по ID.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Метод получает список мероприятий по фильтру.
    /// </summary>
    /// <param name="title">Заголовок.</param>
    /// <param name="from">Дата начала.</param>
    /// <param name="to">Дата завершения.</param>
    /// <param name="page">Номер страницы.</param>
    /// <param name="pageSize">Количество элементов на странице.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<PaginatedResult<Event>> GetListAsync(string? title, DateTime? from, DateTime? to, int page, int pageSize, CancellationToken ct = default);

    /// <summary>
    /// Метод добавляет мероприятие.
    /// </summary>
    /// <param name="eventItem">Мероприятие.</param>
    /// <param name="ct">Токен отмены.</param>
    Task AddAsync(Event eventItem, CancellationToken ct = default);

    /// <summary>
    /// Метод обновляет мероприятие.
    /// </summary>
    /// <param name="eventItem">Мероприятие.</param>
    /// <param name="ct">Токен отмены.</param>
    Task UpdateAsync(Event eventItem, CancellationToken ct = default);

    /// <summary>
    /// Метод удаляет мероприятие.
    /// </summary>
    /// <param name="eventItem">Мероприятие.</param>
    /// <param name="ct">Токен отмены.</param>
    Task DeleteAsync(Event eventItem, CancellationToken ct = default);

    /// <summary>
    /// Метод атомарно бронирует одно место на мероприятии.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Возвращает успешно или нет.</returns>
    Task<bool> ReserveSeatsAsync(Guid eventId, CancellationToken ct = default);

    /// <summary>
    /// Метод атомарно освобождает одно место на мероприятии.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Возвращает успешно или нет.</returns>
    Task<bool> ReleaseSeatsAsync(Guid eventId, CancellationToken ct = default);

    /// <summary>
    /// Метод сохраняет изменения в базе данных.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
