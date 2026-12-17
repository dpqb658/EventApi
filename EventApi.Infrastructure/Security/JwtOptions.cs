using EventApi.Infrastructure.Constants;
using Microsoft.Extensions.Configuration;
using System.Text;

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

    /// <summary>
    /// Метод читает параметры из секции «Jwt» конфигурации и проверяет их.
    /// </summary>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Параметры JWT-токена.</returns>
    /// <exception cref="InvalidOperationException">Секция «Jwt» заполнена неверно.</exception>
    public static JwtOptions Create(IConfiguration configuration)
    {
        var secret = configuration["Jwt:Secret"] ?? string.Empty;
        var issuer = configuration["Jwt:Issuer"] ?? string.Empty;
        var audience = configuration["Jwt:Audience"] ?? string.Empty;

        if (Encoding.UTF8.GetByteCount(secret) < 32)
        {
            throw new InvalidOperationException(JwtErrorMessages.SecretTooShort);
        }

        if (string.IsNullOrWhiteSpace(issuer))
        {
            throw new InvalidOperationException(JwtErrorMessages.IssuerMissing);
        }

        if (string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException(JwtErrorMessages.AudienceMissing);
        }

        if (!int.TryParse(configuration["Jwt:ExpiresInMinutes"], out var expiresInMinutes) || expiresInMinutes <= 0)
        {
            throw new InvalidOperationException(JwtErrorMessages.ExpiresInMinutesInvalid);
        }

        return new JwtOptions
        {
            Secret = secret,
            Issuer = issuer,
            Audience = audience,
            ExpiresInMinutes = expiresInMinutes
        };
    }
}
