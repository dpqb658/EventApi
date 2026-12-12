namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с сообщениями об ошибках.
/// </summary>
public static class ErrorMessages
{
    /// <summary>
    /// Сообщение о ненайденном мероприятии.
    /// </summary>
    public const string EventNotFound = "Мероприятие с идентификатором «{0}» не найдено.";

    /// <summary>
    /// Сообщение о ненайденном бронировании.
    /// </summary>
    public const string BookingNotFound = "Бронь с идентификатором «{0}» не найдена.";

    /// <summary>
    /// Сообщение об ошибке сервиса обработки задач бронирования.
    /// </summary>
    public const string BookingProcessingServiceError = "В сервисе обработки задач бронирования произошла ошибка.";

    /// <summary>
    /// Сообщение об ошибке при обработке записи бронирования.
    /// </summary>
    public const string ProcessBookingError = "Ошибка обработки записи бронирования «{Id}».";

    /// <summary>
    /// Сообщение об непредвиденной ошибке.
    /// </summary>
    public const string InternalServerError = "Произошла непредвиденная ошибка.";

    /// <summary>
    /// Сообщение об отсутствии свободных мест на мероприятии.
    /// </summary>
    public const string NoAvailableSeatsError = "На мероприятии «{0}» нет свободных мест.";

    /// <summary>
    /// Сообщение об ошибке при отклонении бронирования.
    /// </summary>
    public const string BookingRejectError = "Не удалось отклонить бронирование «{Id}».";

    /// <summary>
    /// Сообщение об ошибке при освобождения места.
    /// </summary>
    public const string SeatReleaseError = "Не удалось освободить место для мероприятия «{EventId}».";

    /// <summary>
    /// Сообщение об ошибке, что мероприятие уже началось.
    /// </summary>
    public const string EventAlreadyStarted = "Мероприятие «{0}» уже началось.";

    /// <summary>
    /// Сообщение об ошибке, что превышен лимит активных броней.
    /// </summary>
    public const string BookingLimitExceeded = "У пользователя «{0}» не может быть больше {1} активных броней.";
}
