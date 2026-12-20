using EventApi.Middleware.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace EventApi.Web.Extensions;

/// <summary>
/// Регистрация JWT аутентификации.
/// </summary>
public static class JwtServiceCollectionExtensions
{
    private static readonly JsonSerializerOptions ProblemJsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Настраивает JWT аутентификацию и единообразные ответы 401 и 403.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection("Jwt");
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwt["Issuer"],
                ValidateAudience = true,
                ValidAudience = jwt["Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwt["Secret"] ?? string.Empty)
                )
            };
            options.Events = new JwtBearerEvents
            {
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.Headers.WWWAuthenticate = "Bearer";
                    await WriteProblemDetailsAsync(
                        context.HttpContext,
                        StatusCodes.Status401Unauthorized,
                        ProblemDetailsTypes.Unauthorized,
                        ProblemDetailsTitles.Unauthorized,
                        ProblemDetailsDescriptions.Unauthorized);
                },
                OnForbidden = context => WriteProblemDetailsAsync(
                    context.HttpContext,
                    StatusCodes.Status403Forbidden,
                    ProblemDetailsTypes.Forbidden,
                    ProblemDetailsTitles.Forbidden,
                    ProblemDetailsDescriptions.Forbidden)
            };
        });

        return services;
    }

    /// <summary>
    /// Записывает ProblemDetails с заданным кодом ответа.
    /// </summary>
    /// <param name="context">Контекст текущего HTTP-запроса.</param>
    /// <param name="statusCode">Код состояния HTTP.</param>
    /// <param name="type">URI ошибки.</param>
    /// <param name="title">Краткое описание ошибки.</param>
    /// <param name="detail">Подробное описание ошибки.</param>
    private static async Task WriteProblemDetailsAsync(HttpContext context, int statusCode, string type, string title, string detail)
    {
        context.Response.StatusCode = statusCode;

        var error = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = statusCode,
            Detail = detail,
            Instance = context.Request.Path
        };

        await context.Response.WriteAsJsonAsync(
            error,
            options: ProblemJsonOptions,
            contentType: MediaTypeNames.Application.ProblemJson
        );
    }
}
