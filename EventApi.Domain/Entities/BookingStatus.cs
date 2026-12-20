namespace EventApi.Domain.Entities;

/// <summary>
/// Статус брони.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Бронь ожидает обработки.
    /// </summary>
    Pending,

    /// <summary>
    /// Бронь подтверждена.
    /// </summary>
    Confirmed,

    /// <summary>
    /// Бронь отклонена.
    /// </summary>
    Rejected,

    /// <summary>
    /// Бронь отменена.
    /// </summary>
    Cancelled
}
