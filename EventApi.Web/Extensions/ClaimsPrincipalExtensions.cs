using EventApi.Domain.Entities;
using System.Security.Claims;

namespace EventApi.Web.Extensions;

/// <summary>
/// Методы расширения для чтения данных пользователя из ClaimsPrincipal.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>
    /// Метод возвращает идентификатор пользователя из claims или null, если claim отсутствует или некорректен.
    /// </summary>
    /// <param name="user">Пользователь запроса.</param>
    /// <returns>Уникальный идентификатор пользователя или null.</returns>
    /// <exception cref="ArgumentNullException">Пользователь запроса равен null.</exception>
    public static Guid? GetUserId(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;
    }

    /// <summary>
    /// Метод возвращает роль пользователя из claims или null, если claim отсутствует или некорректен.
    /// </summary>
    /// <param name="user">Пользователь запроса.</param>
    /// <returns>Роль пользователя или null.</returns>
    /// <exception cref="ArgumentNullException">Пользователь запроса равен null.</exception>
    public static UserRole? GetRole(this ClaimsPrincipal user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return Enum.TryParse<UserRole>(user.FindFirstValue(ClaimTypes.Role), out var role) && Enum.IsDefined(role) ? role : null;
    }
}
