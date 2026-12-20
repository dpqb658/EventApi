namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с правилами и ограничениями мероприятия.
/// </summary>
public static class EventRules
{
    /// <summary>
    /// Минимальное количество мест.
    /// </summary>
    public const int TotalSeatsMin = 1;

    /// <summary>
    /// Максимальное количество мест.
    /// </summary>
    public const int TotalSeatsMax = int.MaxValue;
}
