using EventApi.Application.Background;
using EventApi.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EventApi.Application.Extensions;

/// <summary>
/// Регистрация зависимостей слоя Application.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует сервисы приложения.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IUserService, UserService>();
        services.AddHostedService<BookingProcessingService>();

        return services;
    }
}
