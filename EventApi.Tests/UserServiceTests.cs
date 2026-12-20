using EventApi.Application.Abstractions;
using EventApi.Application.Services;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using EventApi.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EventApi.Tests;

public class UserServiceTests : IAsyncDisposable
{
    private readonly ServiceHelper _serviceHelper;
    private readonly IUserService _userService;

    public UserServiceTests()
    {
        _serviceHelper = ServiceHelper.Create();
        _userService = _serviceHelper.GetService<IUserService>();
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceHelper.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Проверяет, что при регистрации создаётся пользователь
    /// с хешем пароля и заданной ролью.
    /// </summary>
    [Fact]
    public async Task Register_ShouldCreateUserWithPasswordHashAndRole()
    {
        // Arrange
        var passwordHasher = new PasswordHasher();

        // Act
        await _userService.RegisterAsync("Логин", "Пароль12", UserRole.Admin);

        // Assert
        await using var readScope = _serviceHelper.CreateScope();
        var userRepository = readScope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = await userRepository.GetByLoginAsync("Логин");

        Assert.NotNull(user);
        Assert.Equal(passwordHasher.Hash("Пароль12"), user.PasswordHash);
        Assert.NotEqual("Пароль12", user.PasswordHash);
        Assert.Equal(UserRole.Admin, user.Role);
    }

    /// <summary>
    /// Проверяет, что при регистрации без роли создаётся пользователь с ролью User.
    /// </summary>
    [Fact]
    public async Task Register_ShouldCreateUserWithGivenUserRole()
    {
        // Act
        await _userService.RegisterAsync("Логин", "Пароль12", UserRole.User);

        // Assert
        await using var readScope = _serviceHelper.CreateScope();
        var userRepository = readScope.ServiceProvider.GetRequiredService<IUserRepository>();
        var user = await userRepository.GetByLoginAsync("Логин");

        Assert.NotNull(user);
        Assert.Equal(UserRole.User, user.Role);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при регистрации если логин уже занят без учёта регистра.
    /// </summary>
    /// <param name="login">Логин.</param>
    [Theory]
    [InlineData("Логин")]
    [InlineData("логин")]
    [InlineData("ЛОГИН")]
    public async Task Register_ShouldThrowValidationException_WhenLoginIsAlreadyTaken(string login)
    {
        // Arrange
        await _userService.RegisterAsync("Логин", "Пароль12", UserRole.User);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _userService.RegisterAsync(login, "Пароль123", UserRole.User)
        );

        // Assert
        Assert.Equal(ValidationMessages.LoginAlreadyTaken, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при регистрации с пустым логином.
    /// </summary>
    /// <param name="login">Пустое значение логина.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Register_ShouldThrowValidationException_WhenLoginIsEmpty(string? login)
    {
        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _userService.RegisterAsync(login!, "Пароль12", UserRole.User)
        );

        // Assert
        Assert.Equal(ValidationMessages.LoginRequired, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при регистрации с пустым паролем.
    /// </summary>
    /// <param name="password">Пустое значение пароля.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Register_ShouldThrowValidationException_WhenPasswordIsEmpty(string? password)
    {
        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _userService.RegisterAsync("Логин", password!, UserRole.User)
        );

        // Assert
        Assert.Equal(ValidationMessages.PasswordRequired, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если длина логина вне допустимого диапазона.
    /// </summary>
    /// <param name="length">Длина логина.</param>
    [Theory]
    [InlineData(ColumnLengths.LoginMinLength - 1)]
    [InlineData(ColumnLengths.LoginMaxLength + 1)]
    public async Task Register_ShouldThrowValidationException_WhenLoginLengthIsOutOfRange(int length)
    {
        // Arrange
        var login = new string('a', length);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _userService.RegisterAsync(login, "Пароль12", UserRole.User)
        );

        // Assert
        Assert.Equal(ValidationMessages.LoginLengthRange, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если длина пароля вне допустимого диапазона.
    /// </summary>
    /// <param name="length">Длина пароля.</param>
    [Theory]
    [InlineData(ColumnLengths.PasswordMinLength - 1)]
    [InlineData(ColumnLengths.PasswordMaxLength + 1)]
    public async Task Register_ShouldThrowValidationException_WhenPasswordLengthIsOutOfRange(int length)
    {
        // Arrange
        var password = new string('a', length);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _userService.RegisterAsync("Логин", password, UserRole.User)
        );

        // Assert
        Assert.Equal(ValidationMessages.PasswordLengthRange, exception.Message);
    }

    /// <summary>
    /// Проверяет, что при верных учётных данных возвращается токен.
    /// </summary>
    [Fact]
    public async Task Login_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        await _userService.RegisterAsync("Логин", "Пароль12", UserRole.User);

        // Act
        var token = await _userService.LoginAsync("Логин", "Пароль12");

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    /// <summary>
    /// Проверяет, что есть ошибка при авторизации с неизвестным логином или неверным паролем.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    [Theory]
    [InlineData("Логин1", "Пароль12")]
    [InlineData("Логин", "пароль123")]
    public async Task Login_ShouldThrowValidationException_WhenCredentialsAreInvalid(string login, string password)
    {
        // Arrange
        await _userService.RegisterAsync("Логин", "Пароль12", UserRole.User);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => _userService.LoginAsync(login, password)
        );

        // Assert
        Assert.Equal(ValidationMessages.InvalidCredentials, exception.Message);
    }
}
