using EventApi.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventApi.Infrastructure.Extensions;

/// <summary>
/// Применение миграций базы данных.
/// </summary>
public static class InfrastructureServiceProviderExtensions
{
    /// <summary>
    /// Применяет миграции базы данных.
    /// </summary>
    /// <param name="serviceProvider">Провайдер сервисов приложения.</param>
    public static void MigrateDatabase(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
    }
}
