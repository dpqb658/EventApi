namespace EventApi.Middleware.Constants;

/// <summary>
/// Класс с кратким описанием ошибок.
/// </summary>
public static class ProblemDetailsTitles
{
    /// <summary>
    /// Краткое описание ошибки валидации.
    /// </summary>
    public const string Validation = "Ошибка валидации.";

    /// <summary>
    /// Краткое описание ошибки ресурс не найден.
    /// </summary>
    public const string NotFound = "Ресурс не найден.";

    /// <summary>
    /// Краткое описание ошибки об отсутствии свободных мест на мероприятии.
    /// </summary>
    public const string NoAvailableSeats = "Нет свободных мест.";

    /// <summary>
    /// Краткое описание ошибки об отсутствии прав на операцию.
    /// </summary>
    public const string Forbidden = "Нет прав на операцию.";

    /// <summary>
    /// Краткое описание ошибки, что мероприятие уже началось.
    /// </summary>
    public const string EventAlreadyStarted = "Мероприятие уже началось.";

    /// <summary>
    /// Краткое описание ошибки, что превышено максимальное количество активных броней.
    /// </summary>
    public const string BookingLimitExceeded = "Превышено максимальное количество активных броней.";

    /// <summary>
    /// Краткое описание ошибки, что бронь уже отменена.
    /// </summary>
    public const string BookingAlreadyCancelled = "Бронь уже отменена.";

    /// <summary>
    /// Краткое описание ошибки, что бронь уже отклонена.
    /// </summary>
    public const string BookingAlreadyRejected = "Бронь уже отклонена.";

    /// <summary>
    /// Краткое описание ошибки аутентификации.
    /// </summary>
    public const string Unauthorized = "Требуется аутентификация.";
}
