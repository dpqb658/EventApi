namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с сообщениями об ошибках.
/// </summary>
public static class ErrorMessages
{
    /// <summary>
    /// Сообщение об ошибке, что мероприятие не найдено.
    /// </summary>
    public const string EventNotFound = "Мероприятие с идентификатором «{0}» не найдено.";

    /// <summary>
    /// Сообщение об ошибке, что бронь не найдена.
    /// </summary>
    public const string BookingNotFound = "Бронь с идентификатором «{0}» не найдена.";

    /// <summary>
    /// Сообщение об ошибке, что в сервисе обработки броней произошла ошибка.
    /// </summary>
    public const string BookingProcessingServiceError = "В сервисе обработки броней произошла ошибка.";

    /// <summary>
    /// Сообщение об ошибке при обработке записи брони.
    /// </summary>
    public const string ProcessBookingError = "Ошибка обработки записи брони «{Id}».";

    /// <summary>
    /// Сообщение об непредвиденной ошибке.
    /// </summary>
    public const string InternalServerError = "Произошла непредвиденная ошибка.";

    /// <summary>
    /// Сообщение об отсутствии свободных мест на мероприятии.
    /// </summary>
    public const string NoAvailableSeatsError = "На мероприятии «{0}» нет свободных мест.";

    /// <summary>
    /// Сообщение об ошибке при отклонении брони.
    /// </summary>
    public const string BookingRejectError = "Не удалось отклонить бронь «{Id}».";

    /// <summary>
    /// Сообщение об ошибке при освобождения места.
    /// </summary>
    public const string SeatReleaseError = "Не удалось освободить место для мероприятия «{EventId}».";

    /// <summary>
    /// Сообщение об ошибке, что пользователь не найден.
    /// </summary>
    public const string UserNotFound = "Пользователь с идентификатором «{0}» не найден.";

    /// <summary>
    /// Сообщение об ошибке, что мероприятие уже началось.
    /// </summary>
    public const string EventAlreadyStarted = "Мероприятие «{0}» уже началось.";

    /// <summary>
    /// Сообщение об ошибке, что превышено максимальное количество активных броней.
    /// </summary>
    public const string BookingLimitExceeded = "У пользователя «{0}» не может быть больше {1} активных броней.";

    /// <summary>
    /// Сообщение об ошибке, что нет прав на отмену брони.
    /// </summary>
    public const string BookingCancelForbidden = "Нет прав на отмену брони «{0}».";

    /// <summary>
    /// Сообщение об ошибке, что бронь уже отменена.
    /// </summary>
    public const string BookingAlreadyCancelled = "Бронь «{0}» уже отменена.";

    /// <summary>
    /// Сообщение об ошибке, что бронь уже отклонена.
    /// </summary>
    public const string BookingAlreadyRejected = "Бронь «{0}» уже отклонена.";
}
