namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с правилами и ограничениями броней.
/// </summary>
public static class BookingRules
{
    /// <summary>
    /// Максимальное количество активных броней у пользователя.
    /// </summary>
    public const int MaxActiveBookings = 10;
}
