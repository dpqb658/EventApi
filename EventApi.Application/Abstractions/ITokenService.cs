using EventApi.Domain.Entities;

namespace EventApi.Application.Abstractions;

/// <summary>
/// Интерфейс для генерации JWT токена.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Метод генерирует токен для пользователя.
    /// </summary>
    /// <param name="user">Пользователь.</param>
    string GenerateToken(User user);
}
