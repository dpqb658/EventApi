namespace EventApi.Application.Abstractions;

/// <summary>
/// Интерфейс для хеширования пароля.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Метод возвращает хеш пароля.
    /// </summary>
    /// <param name="password">Пароль.</param>
    string Hash(string password);

    /// <summary>
    /// Метод проверяет, соответствует ли пароль хешу.
    /// </summary>
    /// <param name="password">Пароль.</param>
    /// <param name="hash">Хеш пароля.</param>
    bool Verify(string password, string hash);
}
