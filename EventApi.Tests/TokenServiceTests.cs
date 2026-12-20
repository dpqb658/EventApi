using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Infrastructure.Security;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace EventApi.Tests;

public class TokenServiceTests
{
    /// <summary>
    /// Проверяет, что токен содержит пользовательские claims логина и роли.
    /// </summary>
    [Fact]
    public void GenerateToken_ShouldContainLoginAndRoleClaims()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var token = GenerateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        // Assert
        Assert.Equal(user.Login, jwt.Claims.Single(c => c.Type == "login").Value);
        Assert.Equal(user.Role.ToString(), jwt.Claims.Single(c => c.Type == "role").Value);
    }

    /// <summary>
    /// Проверяет, что токен содержит зарегистрированные claims по RFC 7519.
    /// </summary>
    [Fact]
    public void GenerateToken_ShouldContainRegisteredClaims()
    {
        // Arrange
        var user = CreateUser();
        var options = ServiceHelper.TestJwtOptions;
        var before = DateTimeOffset.UtcNow.AddSeconds(-1).ToUnixTimeSeconds();

        // Act
        var token = GenerateToken(user);
        var after = DateTimeOffset.UtcNow.AddSeconds(1).ToUnixTimeSeconds();
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        // Assert
        Assert.Equal(options.Issuer, jwt.Issuer);
        Assert.Equal(user.Id.ToString(), jwt.Subject);
        Assert.Equal(options.Audience, Assert.Single(jwt.Audiences));

        var iatClaim = jwt.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Iat);
        var issuedAt = long.Parse(iatClaim.Value);

        Assert.Equal(ClaimValueTypes.Integer64, iatClaim.ValueType);
        Assert.InRange(issuedAt, before, after);
        Assert.Equal(issuedAt, jwt.Payload.NotBefore!.Value);
        Assert.Equal(TimeSpan.FromMinutes(options.ExpiresInMinutes), jwt.ValidTo - jwt.ValidFrom);
    }

    /// <summary>
    /// Проверяет, что токен подписан алгоритмом HS256 и проходит валидацию с теми же параметрами,
    /// идентификатор пользователя читается как NameIdentifier, роль как Role.
    /// </summary>
    [Fact]
    public void GenerateToken_ShouldBeValidWithSameOptions()
    {
        // Arrange
        var user = CreateUser();
        var options = ServiceHelper.TestJwtOptions;
        var token = GenerateToken(user);

        // Act
        var principal = new JwtSecurityTokenHandler().ValidateToken(
            token,
            CreateValidationParameters(options),
            out var validatedToken
        );

        // Assert
        var jwtToken = Assert.IsType<JwtSecurityToken>(validatedToken);
        Assert.Equal(SecurityAlgorithms.HmacSha256, jwtToken.Header.Alg);
        Assert.Equal("JWT", jwtToken.Header.Typ);

        var nameIdentifierClaim = principal.FindFirst(ClaimTypes.NameIdentifier);
        var roleClaim = principal.FindFirst(ClaimTypes.Role);

        Assert.NotNull(nameIdentifierClaim);
        Assert.NotNull(roleClaim);
        Assert.Equal(user.Id.ToString(), nameIdentifierClaim.Value);
        Assert.Equal(user.Role.ToString(), roleClaim.Value);
    }

    /// <summary>
    /// Создаёт пользователя для генерации токена.
    /// </summary>
    private static User CreateUser()
    {
        return User.Create(
            "Логин",
            new string('a', ColumnLengths.PasswordHashLength),
            UserRole.Admin
        );
    }

    /// <summary>
    /// Генерирует токен для пользователя на тестовых параметрах.
    /// </summary>
    private static string GenerateToken(User user)
    {
        return new JwtTokenService(ServiceHelper.TestJwtOptions).GenerateToken(user);
    }

    /// <summary>
    /// Создаёт параметры валидации токена из тестовой конфигурации.
    /// </summary>
    private static TokenValidationParameters CreateValidationParameters(JwtOptions options)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = options.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Secret)),
            ValidateLifetime = true
        };
    }
}
