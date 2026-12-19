using Microsoft.OpenApi;
using System.Reflection;

namespace EventApi.Web.Extensions;

/// <summary>
/// Регистрация документации Swagger.
/// </summary>
public static class SwaggerServiceCollectionExtensions
{
    /// <summary>
    /// Настраивает в Swagger XML-комментарии и схему безопасности Bearer.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            // Путь к XML-файлу с документацией
            var webXmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var webXmlPath = Path.Combine(AppContext.BaseDirectory, webXmlFile);
            if (File.Exists(webXmlPath))
            {
                options.IncludeXmlComments(webXmlPath);
            }

            // Путь к XML-файлу с документацией сборки Application
            var appXmlPath = Path.Combine(AppContext.BaseDirectory, "EventApi.Application.xml");
            if (File.Exists(appXmlPath))
            {
                options.IncludeXmlComments(appXmlPath);
            }

            // Схема безопасности Bearer
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document, null)] = []
            });
        });

        return services;
    }
}
