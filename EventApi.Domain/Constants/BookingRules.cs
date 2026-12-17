namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с правилами и ограничениями бронирования.
/// </summary>
public static class BookingRules
{
    /// <summary>
    /// Максимальное число активных броней у пользователя.
    /// </summary>
    public const int MaxActiveBookings = 10;
}
