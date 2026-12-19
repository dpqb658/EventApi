namespace EventApi.Middleware.Constants;

/// <summary>
/// Класс с подробными описанием ошибок.
/// </summary>
public static class ProblemDetailsDescriptions
{
    /// <summary>
    /// Подробное описание ошибки аутентификации.
    /// </summary>
    public const string Unauthorized = "Отсутствует токен или он недействителен.";

    /// <summary>
    /// Подробное описание ошибки отсутствия прав на операцию.
    /// </summary>
    public const string Forbidden = "Недостаточно прав для выполнения операции.";
}
