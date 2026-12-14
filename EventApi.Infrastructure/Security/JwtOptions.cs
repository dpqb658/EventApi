namespace EventApi.Infrastructure.Security;

/// <summary>
/// Параметры JWT-токена из секции «Jwt» конфигурации.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>
    /// Секрет для подписи токена.
    /// </summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>
    /// Издатель токена.
    /// </summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>
    /// Аудитория токена.
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Срок жизни токена в минутах.
    /// </summary>
    public int ExpiresInMinutes { get; set; }
}
