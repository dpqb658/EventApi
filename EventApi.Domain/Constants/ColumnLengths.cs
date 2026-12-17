namespace EventApi.Domain.Constants;

/// <summary>
/// Класс с длинами колонок.
/// </summary>
public static class ColumnLengths
{
    /// <summary>
    /// Максимальная длина заголовка.
    /// </summary>
    public const int TitleMaxLength = 250;

    /// <summary>
    /// Максимальная длина описания.
    /// </summary>
    public const int DescriptionMaxLength = 2000;

    /// <summary>
    /// Максимальная длина логина.
    /// </summary>
    public const int LoginMaxLength = 64;

    /// <summary>
    /// Длина хеша пароля.
    /// </summary>
    public const int PasswordHashLength = 64;

    /// <summary>
    /// Максимальная длина роли.
    /// </summary>
    public const int RoleMaxLength = 20;
}
