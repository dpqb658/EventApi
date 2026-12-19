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
    /// Минимальная длина логина.
    /// </summary>
    public const int LoginMinLength = 3;

    /// <summary>
    /// Максимальная длина логина.
    /// </summary>
    public const int LoginMaxLength = 64;

    /// <summary>
    /// Минимальная длина пароля.
    /// </summary>
    public const int PasswordMinLength = 8;

    /// <summary>
    /// Максимальная длина пароля.
    /// </summary>
    public const int PasswordMaxLength = 256;

    /// <summary>
    /// Длина хеша пароля.
    /// </summary>
    public const int PasswordHashLength = 64;

    /// <summary>
    /// Максимальная длина роли.
    /// </summary>
    public const int RoleMaxLength = 20;
}
