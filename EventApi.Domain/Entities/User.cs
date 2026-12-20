using EventApi.Domain.Constants;
using EventApi.Domain.Exceptions;

namespace EventApi.Domain.Entities;

/// <summary>
/// Класс, содержащий информацию о пользователе.
/// </summary>
public class User
{
    /// <summary>
    /// Конструктор для EF Core.
    /// </summary>
    private User() { }

    /// <summary>
    /// Уникальный идентификатор.
    /// </summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>
    /// Логин.
    /// </summary>
    public string Login { get; private set; } = string.Empty;

    /// <summary>
    /// Хеш пароля.
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;

    /// <summary>
    /// Роль.
    /// </summary>
    public UserRole Role { get; private set; }

    /// <summary>
    /// Метод создаёт нового пользователя.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="passwordHash">Хеш пароля.</param>
    /// <param name="role">Роль.</param>
    public static User Create(string login, string passwordHash, UserRole role)
    {
        ValidateLogin(login);

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ValidationException(ValidationMessages.PasswordHashRequired);
        }

        return new User
        {
            Login = login,
            PasswordHash = passwordHash,
            Role = role
        };
    }

    /// <summary>
    /// Валидация логина.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <exception cref="ValidationException"></exception>
    private static void ValidateLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ValidationException(ValidationMessages.LoginRequired);
        }

        if (login.Length < ColumnLengths.LoginMinLength || login.Length > ColumnLengths.LoginMaxLength)
        {
            throw new ValidationException(ValidationMessages.LoginLengthRange);
        }
    }
}
