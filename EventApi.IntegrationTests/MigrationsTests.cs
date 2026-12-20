using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace EventApi.IntegrationTests;

[Collection("Database")]
public class MigrationsTests(DatabaseHelper helper)
{
    private readonly ServiceHelper _serviceHelper = new(helper);

    /// <summary>
    /// Проверяет, что миграции создают таблицы events, bookings,
    /// users и __EFMigrationsHistory.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldCreateTables_EventsAndBookings()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        await using var context = helper.CreateContext();

        // Act
        var tableNames = await context.Database
            .SqlQueryRaw<string>(
                """
                SELECT table_name
                  FROM information_schema.tables
                 WHERE table_schema = 'public'
                """
            )
            .ToListAsync();

        // Assert
        Assert.Contains("events", tableNames);
        Assert.Contains("bookings", tableNames);
        Assert.Contains("users", tableNames);
        Assert.Contains("__EFMigrationsHistory", tableNames);
    }

    /// <summary>
    /// Проверяет, что база данных не даёт создать бронь
    /// с несуществующим идентификатором мероприятия.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldEnforceForeignKey_FromBookingsToEvents()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var user = await _serviceHelper.CreateUserAsync();
        await using var context = helper.CreateContext();
        var bookingRepository = new BookingRepository(context);
        await bookingRepository.AddAsync(Booking.Create(Guid.NewGuid(), user.Id));

        // Act
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => bookingRepository.SaveChangesAsync());

        // Assert
        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, postgresException.SqlState);
    }

    /// <summary>
    /// Проверяет каскадное удаление броней при удалении мероприятия.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldCascadeDeleteBookings_WhenEventDeleted()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var (eventItem, booking) = await _serviceHelper.CreateEventWithBookingAsync();

        await using var actContext = helper.CreateContext();
        var eventRepository = new EventRepository(actContext);
        var eventToDelete = await eventRepository.GetByIdAsync(eventItem.Id);
        Assert.NotNull(eventToDelete);

        // Act
        await eventRepository.DeleteAsync(eventToDelete);
        await eventRepository.SaveChangesAsync();

        // Assert
        await using var verifyContext = helper.CreateContext();
        var loaded = await new BookingRepository(verifyContext).GetByIdAsync(booking.Id);
        Assert.Null(loaded);
    }

    /// <summary>
    /// Проверяет, что есть ошибка, если количество свободных мест меньше 0.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldEnforceCheckConstraint_OnAvailableSeats()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        await using var context = helper.CreateContext();

        // Act
        var exception = await Assert.ThrowsAsync<PostgresException>(
            () => context.Database.ExecuteSqlInterpolatedAsync(
                $"""
                UPDATE events
                   SET available_seats = -1
                 WHERE id = {eventItem.Id}
                """
            )
        );

        // Assert
        Assert.Equal(PostgresErrorCodes.CheckViolation, exception.SqlState);
    }

    /// <summary>
    /// Проверяет идемпотентность миграций при повторном применении.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldBeIdempotent_WhenAppliedTwice()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        await using var context = helper.CreateContext();

        // Act
        await context.Database.MigrateAsync();
        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

        // Assert
        Assert.Empty(pendingMigrations);
    }

    /// <summary>
    /// Проверяет, что база данных не даёт создать пользователя
    /// с занятым логином.
    /// </summary>
    /// <param name="login">Логин.</param>
    [Theory]
    [InlineData("Логин")]
    [InlineData("логин")]
    [InlineData("ЛОГИН")]
    public async Task Migrate_ShouldEnforceUniqueIndex_OnUserLogin(string login)
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        await _serviceHelper.CreateUserAsync("Логин");

        await using var context = helper.CreateContext();
        var repository = new UserRepository(context);
        await repository.AddAsync(
            User.Create(
                login,
                new string('a', ColumnLengths.PasswordHashLength),
                UserRole.User
            )
        );

        // Act
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => repository.SaveChangesAsync());

        // Assert
        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, postgresException.SqlState);
    }

    /// <summary>
    /// Проверяет, что база данных не даёт создать бронь
    /// с несуществующим идентификатором пользователя.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldEnforceForeignKey_FromBookingsToUsers()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();

        await using var context = helper.CreateContext();
        var bookingRepository = new BookingRepository(context);
        await bookingRepository.AddAsync(Booking.Create(eventItem.Id, Guid.NewGuid()));

        // Act
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => bookingRepository.SaveChangesAsync());

        // Assert
        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, postgresException.SqlState);
    }

    /// <summary>
    /// Проверяет, что база данных запрещает удалять пользователя с бронями.
    /// </summary>
    [Fact]
    public async Task Migrate_ShouldRestrictUserDeletion_WhenUserHasBookings()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        await _serviceHelper.CreateEventWithBookingAsync();
        await using var context = helper.CreateContext();

        // Act
        var exception = await Assert.ThrowsAsync<PostgresException>(
            () => context.Database.ExecuteSqlRawAsync("DELETE FROM users")
        );

        // Assert
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, exception.SqlState);
    }
}
