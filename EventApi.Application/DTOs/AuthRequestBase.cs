using EventApi.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace EventApi.Application.DTOs;

/// <summary>
/// Общая модель запроса для аутентификации.
/// </summary>
public abstract class AuthRequestBase
{
    /// <summary>
    /// Логин.
    /// </summary>
    [Required(ErrorMessage = ValidationMessages.LoginRequired)]
    [StringLength(ColumnLengths.LoginMaxLength, MinimumLength = ColumnLengths.LoginMinLength, ErrorMessage = ValidationMessages.LoginLengthRange)]
    public string? Login { get; set; }

    /// <summary>
    /// Пароль.
    /// </summary>
    [Required(ErrorMessage = ValidationMessages.PasswordRequired)]
    [StringLength(ColumnLengths.PasswordMaxLength, MinimumLength = ColumnLengths.PasswordMinLength, ErrorMessage = ValidationMessages.PasswordLengthRange)]
    public string? Password { get; set; }
}
