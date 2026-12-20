namespace EventApi.Middleware.Constants;

/// <summary>
/// Класс с URI ошибок.
/// </summary>
public static class ProblemDetailsTypes
{
    /// <summary>
    /// URI ошибки валидации.
    /// </summary>
    public const string Validation = "/problems/validation";

    /// <summary>
    /// URI ошибки ресурс не найден.
    /// </summary>
    public const string NotFound = "/problems/not-found";

    /// <summary>
    /// URI об отсутствии свободных мест на мероприятии.
    /// </summary>
    public const string NoAvailableSeats = "/problems/no-available-seats";

    /// <summary>
    /// URI ошибки, что отсутствуют права на операцию.
    /// </summary>
    public const string Forbidden = "/problems/forbidden";

    /// <summary>
    /// URI ошибки, что мероприятие уже началось.
    /// </summary>
    public const string EventAlreadyStarted = "/problems/event-already-started";

    /// <summary>
    /// URI ошибки, что превышено максимальное количество активных броней.
    /// </summary>
    public const string BookingLimitExceeded = "/problems/booking-limit-exceeded";

    /// <summary>
    /// URI ошибки, что бронь уже отменена.
    /// </summary>
    public const string BookingAlreadyCancelled = "/problems/booking-already-cancelled";

    /// <summary>
    /// URI ошибки, что бронь уже отклонена.
    /// </summary>
    public const string BookingAlreadyRejected = "/problems/booking-already-rejected";

    /// <summary>
    /// URI ошибки аутентификации.
    /// </summary>
    public const string Unauthorized = "/problems/unauthorized";

    /// <summary>
    /// URI непредвиденной ошибки.
    /// </summary>
    public const string InternalServerError = "/problems/internal-server-error";
}
