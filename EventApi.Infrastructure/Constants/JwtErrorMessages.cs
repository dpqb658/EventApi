namespace EventApi.Infrastructure.Constants;

/// <summary>
/// Класс с сообщениями об ошибках конфигурации JWT.
/// </summary>
public static class JwtErrorMessages
{
    /// <summary>
    /// Сообщение о слишком коротком секрете JWT.
    /// </summary>
    public const string SecretTooShort = "Секрет JWT (Jwt:Secret) должен быть не короче 32 байт: алгоритм HS256 требует ключ не менее 256 бит.";

    /// <summary>
    /// Сообщение о неуказанном издателе JWT.
    /// </summary>
    public const string IssuerMissing = "В конфигурации не указан издатель JWT (Jwt:Issuer).";

    /// <summary>
    /// Сообщение о неуказанной аудитории JWT.
    /// </summary>
    public const string AudienceMissing = "В конфигурации не указана аудитория JWT (Jwt:Audience).";

    /// <summary>
    /// Сообщение о некорректном сроке жизни токена JWT.
    /// </summary>
    public const string ExpiresInMinutesInvalid = "Срок жизни токена JWT (Jwt:ExpiresInMinutes) должен быть положительным числом минут.";
}
