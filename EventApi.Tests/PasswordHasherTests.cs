using EventApi.Infrastructure.Security;
using Xunit;

namespace EventApi.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _passwordHasher = new();

    /// <summary>
    /// Проверяет, что верификация пароля корректно обрабатывает значения.
    /// </summary>
    /// <param name="expected">Ожидаемый результат проверки.</param>
    /// <param name="password">Проверяемый пароль.</param>
    [Theory]
    [InlineData(true, "Пароль12")]
    [InlineData(false, "пароль12")]
    [InlineData(false, "Пароль123")]
    public void Verify_ShouldMatchPassword(bool expected, string password)
    {
        // Arrange
        var hash = _passwordHasher.Hash("Пароль12");

        // Act
        var result = _passwordHasher.Verify(password, hash);

        // Assert
        Assert.Equal(expected, result);
    }
}
