namespace EventApi.Domain.Entities;

/// <summary>
/// Класс, содержащий информацию о бронировании мероприятия.
/// </summary>
public class Booking
{
    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private Booking() { }

    /// <summary>
    /// Уникальный идентификатор.
    /// </summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// Идентификатор мероприятия.
    /// </summary>
    public Guid EventId { get; private set; }

    /// <summary>
    /// Мероприятие.
    /// </summary>
    public Event Event { get; private set; } = null!;

    /// <summary>
    /// Идентификатор пользователя.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Пользователь.
    /// </summary>
    public User User { get; private set; } = null!;

    /// <summary>
    /// Текущий статус брони.
    /// </summary>
    public BookingStatus Status { get; private set; } = BookingStatus.Pending;

    /// <summary>
    /// Дата и время создания брони.
    /// </summary>
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата и время обработки брони.
    /// </summary>
    public DateTime? ProcessedAt { get; private set; }

    /// <summary>
    /// Метод создаёт новую бронь для мероприятия.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    public static Booking Create(Guid eventId, Guid userId)
    {
        return new Booking { EventId = eventId, UserId = userId };
    }

    /// <summary>
    /// Обновляет статус бронирования и дату обработки брони.
    /// </summary>
    /// <param name="newStatus">Новый статус бронирования.</param>
    public void ChangeStatus(BookingStatus newStatus)
    {
        Status = newStatus;
        ProcessedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Подтверждает бронь.
    /// </summary>
    public void Confirm() => ChangeStatus(BookingStatus.Confirmed);

    /// <summary>
    /// Отклоняет бронь.
    /// </summary>
    public void Reject() => ChangeStatus(BookingStatus.Rejected);

    /// <summary>
    /// Отменяет бронь.
    /// </summary>
    public void Cancel() => ChangeStatus(BookingStatus.Cancelled);
}
