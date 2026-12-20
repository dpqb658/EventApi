using EventApi.Application.DTOs;
using EventApi.Application.Services;
using EventApi.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventApi.Web.Controllers;

/// <summary>
/// Контроллер для регистрации и авторизации пользователей.
/// </summary>
[ApiController]
[Route("auth")]
public class AuthController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    /// <summary>
    /// Метод регистрирует нового пользователя.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var role = string.IsNullOrWhiteSpace(request.Role)
            ? UserRole.User
            : Enum.Parse<UserRole>(request.Role);

        await _userService.RegisterAsync(request.Login!, request.Password!, role, ct);

        return NoContent();
    }

    /// <summary>
    /// Метод выполняет авторизацию пользователя и возвращает JWT токен.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var token = await _userService.LoginAsync(request.Login!, request.Password!, ct);

        return Ok(new TokenResponse { Token = token });
    }
}
