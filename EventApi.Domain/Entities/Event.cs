using EventApi.Domain.Constants;
using EventApi.Domain.Exceptions;

namespace EventApi.Domain.Entities;

/// <summary>
/// Класс, содержащий информацию о мероприятии.
/// </summary>
public class Event
{
    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private Event() { }

    /// <summary>
    /// Уникальный идентификатор.
    /// </summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// Брони мероприятия.
    /// </summary>
    public ICollection<Booking> Bookings { get; private set; } = [];

    /// <summary>
    /// Заголовок.
    /// </summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>
    /// Описание.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Дата начала.
    /// </summary>
    public DateTime StartAt { get; private set; }

    /// <summary>
    /// Дата завершения.
    /// </summary>
    public DateTime EndAt { get; private set; }

    /// <summary>
    /// Общее количество мест.
    /// </summary>
    public int TotalSeats { get; private set; }

    /// <summary>
    /// Количество свободных мест.
    /// </summary>
    public int AvailableSeats { get; private set; }

    /// <summary>
    /// Метод создаёт новое мероприятие.
    /// </summary>
    /// <param name="title">Заголовок.</param>
    /// <param name="description">Описание.</param>
    /// <param name="startAt">Дата начала.</param>
    /// <param name="endAt">Дата завершения.</param>
    /// <param name="totalSeats">Общее количество мест.</param>
    public static Event Create(string title, string? description, DateTime startAt, DateTime endAt, int totalSeats)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        ValidateDates(startAt, endAt);

        if (totalSeats < EventRules.TotalSeatsMin)
        {
            throw new ValidationException(ValidationMessages.TotalSeatsMin);
        }

        return new Event
        {
            Title = title,
            Description = description,
            StartAt = startAt,
            EndAt = endAt,
            TotalSeats = totalSeats,
            AvailableSeats = totalSeats
        };
    }

    /// <summary>
    /// Метод обновляет мероприятие.
    /// </summary>
    /// <param name="title">Заголовок.</param>
    /// <param name="description">Описание.</param>
    /// <param name="startAt">Дата начала.</param>
    /// <param name="endAt">Дата завершения.</param>
    public void Update(string title, string? description, DateTime startAt, DateTime endAt)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        ValidateDates(startAt, endAt);

        Title = title;
        Description = description;
        StartAt = startAt;
        EndAt = endAt;
    }

    /// <summary>
    /// Валидация заголовка.
    /// </summary>
    /// <param name="title">Заголовок.</param>
    /// <exception cref="ValidationException"></exception>
    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException(ValidationMessages.TitleRequired);
        }

        if (title.Length > ColumnLengths.TitleMaxLength)
        {
            throw new ValidationException(ValidationMessages.TitleTooLong);
        }
    }

    /// <summary>
    /// Валидация описания.
    /// </summary>
    /// <param name="description">Описание.</param>
    /// <exception cref="ValidationException"></exception>
    private static void ValidateDescription(string? description)
    {
        if (description?.Length > ColumnLengths.DescriptionMaxLength)
        {
            throw new ValidationException(ValidationMessages.DescriptionTooLong);
        }
    }

    /// <summary>
    /// Валидация даты завершения.
    /// </summary>
    /// <param name="startAt">Дата начала.</param>
    /// <param name="endAt">Дата завершения.</param>
    /// <exception cref="ValidationException"></exception>
    private static void ValidateDates(DateTime startAt, DateTime endAt)
    {
        if (endAt <= startAt)
        {
            throw new ValidationException(ValidationMessages.EndAtMustBeAfterStartAt);
        }
    }
}
