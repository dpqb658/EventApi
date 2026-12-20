using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace EventApi.Application.DTOs;

/// <summary>
/// Запрос на регистрацию пользователя.
/// </summary>
public class RegisterRequest : AuthRequestBase
{
    /// <summary>
    /// Роль.
    /// </summary>
    [EnumDataType(typeof(UserRole), ErrorMessage = ValidationMessages.RoleInvalid)]
    public string? Role { get; set; }
}
