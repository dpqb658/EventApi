namespace EventApi.Application.DTOs;

/// <summary>
/// Ответ с JWT токеном.
/// </summary>
public class TokenResponse
{
    /// <summary>
    /// JWT токен.
    /// </summary>
    public string Token { get; set; } = string.Empty;
}
