using EventApi.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using Xunit;

namespace EventApi.IntegrationTests;

public class DatabaseHelper : IAsyncLifetime
{
    public readonly DateTime BaseDate = DatabaseHelper.TruncateToMicroseconds(DateTime.UtcNow);

    /// <summary>
    /// Создаёт тестовый контейнер PostgreSQL для интеграционных тестов.
    /// </summary>
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("eventapi_test")
        .Build();

    /// <inheritdoc/>
    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        await using var db = CreateContext();
        await db.Database.MigrateAsync();
    }

    /// <inheritdoc/>
    public async Task DisposeAsync()
    {
        await _postgres.DisposeAsync().AsTask();
    }

    /// <summary>
    /// Метод создаёт новый контекст базы данных.
    /// </summary>
    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;

        return new AppDbContext(options);
    }

    /// <summary>
    /// Метод очищает таблицы events, bookings и users.
    /// </summary>
    public async Task ResetDatabaseAsync()
    {
        await using var context = CreateContext();
        await context.Database.ExecuteSqlRawAsync(
            "TRUNCATE TABLE events, bookings, users RESTART IDENTITY CASCADE"
        );
    }

    /// <summary>
    /// Метод обрезает дату до микросекунд.
    /// </summary>
    /// <param name="date">Исходная дата.</param>
    public static DateTime TruncateToMicroseconds(DateTime date)
    {
        return new DateTime(
            date.Ticks - (date.Ticks % 10),
            date.Kind
        );
    }
}
