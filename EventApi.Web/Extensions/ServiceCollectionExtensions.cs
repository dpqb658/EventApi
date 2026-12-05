using EventApi.Domain.Constants;
using EventApi.Middleware.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace EventApi.Web.Extensions;

/// <summary>
/// Обработчик исключений валидации.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Настраивает валидацию моделей и возвращает единообразный ответ при ошибках валидации.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    public static IServiceCollection AddValidationErrorHandling(this IServiceCollection services)
    {
        // Выполняет валидацию всех свойств.
        services.Configure<MvcOptions>(options =>
        {
            options.ValidateComplexTypesIfChildValidationFails = true;
        });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(x => x.Value!.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                            ? ValidationMessages.InvalidValue
                            : e.ErrorMessage)
                        .ToArray());

                var error = new ValidationProblemDetails(errors)
                {
                    Type = ProblemDetailsTypes.Validation,
                    Title = ProblemDetailsTitles.Validation,
                    Status = StatusCodes.Status400BadRequest,
                    Instance = context.HttpContext.Request.Path
                };

                return new BadRequestObjectResult(error)
                {
                    ContentTypes = { MediaTypeNames.Application.ProblemJson }
                };
            };
        });

        return services;
    }
}
