namespace EventApi.Application.Constants;

/// <summary>
/// Класс с информационными сообщениями.
/// </summary>
public static class InfoMessages
{
    /// <summary>
    /// Сообщение о запуске сервиса для обработки броней в фоне.
    /// </summary>
    public const string BookingServiceStart = "Сервис «BookingProcessingService» запущен.";

    /// <summary>
    /// Сообщение об остановке сервиса для обработки броней в фоне.
    /// </summary>
    public const string BookingServiceStop = "Сервис «BookingProcessingService» остановлен.";

    /// <summary>
    /// Сообщение о количестве обработанных броней.
    /// </summary>
    public const string BookingsProcessed = "Сервис «BookingProcessingService» обработал: {ProcessedCount}.";

    /// <summary>
    /// Сообщение об успешном подтверждении брони.
    /// </summary>
    public const string BookingConfirmed = "Бронь «{Id}» подтверждена.";

    /// <summary>
    /// Сообщение об отклонении брони.
    /// </summary>
    public const string BookingReject = "Бронь «{Id}» отклонена.";
}
