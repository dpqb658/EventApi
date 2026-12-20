namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с правилами и ограничениями пагинации.
/// </summary>
public static class PaginationRules
{
    /// <summary>
    /// Минимальный номер страницы.
    /// </summary>
    public const int PageMin = 1;

    /// <summary>
    /// Максимальный номер страницы.
    /// </summary>
    public const int PageMax = int.MaxValue;

    /// <summary>
    /// Номер страницы по умолчанию.
    /// </summary>
    public const int PageDefault = 1;

    /// <summary>
    /// Минимальное количество элементов на странице.
    /// </summary>
    public const int PageSizeMin = 1;

    /// <summary>
    /// Максимальное количество элементов на странице.
    /// </summary>
    public const int PageSizeMax = 100;

    /// <summary>
    /// Количество элементов на странице по умолчанию.
    /// </summary>
    public const int PageSizeDefault = 10;
}
