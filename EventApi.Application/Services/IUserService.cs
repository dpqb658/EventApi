using EventApi.Domain.Entities;

namespace EventApi.Application.Services;

/// <summary>
/// Интерфейс для регистрации и авторизации пользователя.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Метод регистрирует нового пользователя.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    /// <param name="role">Роль.</param>
    /// <param name="ct">Токен отмены.</param>
    Task RegisterAsync(string login, string password, UserRole role, CancellationToken ct = default);

    /// <summary>
    /// Метод выполняет авторизацию пользователя.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Возвращает JWT токен.</returns>
    Task<string> LoginAsync(string login, string password, CancellationToken ct = default);
}
