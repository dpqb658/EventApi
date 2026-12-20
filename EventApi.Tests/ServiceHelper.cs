using EventApi.Application.Abstractions;
using EventApi.Application.Services;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Infrastructure.DataAccess;
using EventApi.Infrastructure.DataAccess.Repositories;
using EventApi.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace EventApi.Tests;

public class ServiceHelper : IAsyncDisposable
{
    private static readonly DateTime BaseDate = DateTime.UtcNow;

    /// <summary>
    /// Параметры JWT токена для тестов.
    /// </summary>
    public static readonly JwtOptions TestJwtOptions = new()
    {
        Secret = new string('a', 64),
        Issuer = "EventApi.Tests",
        Audience = "EventApi.Tests",
        ExpiresInMinutes = 15
    };

    private readonly ServiceProvider _serviceProvider;
    private readonly AsyncServiceScope _scope;

    private ServiceHelper(ServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _scope = serviceProvider.CreateAsyncScope();
    }

    /// <summary>
    /// Метод создаёт контекст с InMemory-базой и зарегистрированными сервисами.
    /// </summary>
    public static ServiceHelper Create()
    {
        var dbName = Guid.NewGuid().ToString();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options => options
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        services.AddScoped<ITransactionManager, TransactionManager>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService>(new JwtTokenService(TestJwtOptions));
        return new ServiceHelper(services.BuildServiceProvider());
    }

    /// <summary>
    /// Метод возвращает сервис из общего scope.
    /// </summary>
    /// <typeparam name="T">Тип сервиса.</typeparam>
    public T GetService<T>() where T : notnull
    {
        return _scope.ServiceProvider.GetRequiredService<T>();
    }

    /// <summary>
    /// Метод открывает новый scope с собственными сервисами и контекстом.
    /// </summary>
    public AsyncServiceScope CreateScope()
    {
        return _serviceProvider.CreateAsyncScope();
    }

    /// <summary>
    /// Метод создаёт мероприятие с тестовыми данными.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест.</param>
    public async Task<Event> CreateEventAsync(int totalSeats = 10)
    {
        await using var scope = CreateScope();
        var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();

        var eventItem = CreateEvent(totalSeats);
        await eventRepository.AddAsync(eventItem);
        await eventRepository.SaveChangesAsync();

        return eventItem;
    }

    /// <summary>
    /// Метод создаёт мероприятие с одной бронью.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест.</param>
    public async Task<Booking> CreatePendingBookingAsync(int totalSeats = 10)
    {
        await using var scope = CreateScope();
        var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();
        var bookingRepository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var eventItem = CreateEvent(totalSeats);
        await eventRepository.AddAsync(eventItem);

        var user = CreateUser();
        await userRepository.AddAsync(user);

        var booking = Booking.Create(eventItem.Id, user.Id);
        await bookingRepository.AddAsync(booking);

        await eventRepository.SaveChangesAsync();
        return booking;
    }

    /// <summary>
    /// Метод создаёт пользователя с заданной ролью.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="role">Роль.</param>
    public async Task<User> CreateUserAsync(string? login = null, UserRole role = UserRole.User)
    {
        await using var scope = CreateScope();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

        var user = CreateUser(login, role);
        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        return user;
    }

    /// <summary>
    /// Метод создаёт начавшееся, но ещё не закончившееся мероприятие.
    /// </summary>
    public async Task<Event> CreateStartedEventAsync()
    {
        await using var scope = CreateScope();
        var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();

        var eventItem = Event.Create(
            "Заголовок",
            null,
            BaseDate.AddHours(-1),
            BaseDate.AddHours(1),
            10
        );
        await eventRepository.AddAsync(eventItem);
        await eventRepository.SaveChangesAsync();

        return eventItem;
    }

    /// <summary>
    /// Метод возвращает бронь по идентификатору.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    public async Task<Booking?> GetBookingAsync(Guid bookingId)
    {
        await using var scope = CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        return await new BookingRepository(context).GetByIdAsync(bookingId);
    }

    /// <summary>
    /// Периодически вызывает "getValue", пока не выполнится
    /// "condition", либо не истечёт "timeout".
    /// </summary>
    /// <typeparam name="T">Тип возвращаемого значения.</typeparam>
    /// <param name="getValue">Асинхронная функция получения значения.</param>
    /// <param name="condition">Условие, при котором ожидание считается успешным.</param>
    /// <param name="timeout">Максимальное время ожидания.</param>
    /// <returns>Значение, удовлетворяющее условию.</returns>
    public static async Task<T> PollUntilAsync<T>(Func<Task<T>> getValue, Func<T, bool> condition, TimeSpan timeout)
    {
        var start = DateTime.UtcNow;
        var interval = TimeSpan.FromMilliseconds(200);

        while (DateTime.UtcNow - start < timeout)
        {
            var value = await getValue();
            if (condition(value))
            {
                return value;
            }

            await Task.Delay(interval);
        }

        throw new TimeoutException();
    }

    public async ValueTask DisposeAsync()
    {
        await _scope.DisposeAsync();
        await _serviceProvider.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Метод создаёт мероприятие без сохранения в базе данных.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест мероприятия.</param>
    private static Event CreateEvent(int totalSeats)
    {
        return Event.Create(
            "Заголовок",
            null,
            BaseDate.AddDays(1),
            BaseDate.AddDays(1).AddHours(2),
            totalSeats
        );
    }

    /// <summary>
    /// Метод создаёт пользователя без сохранения в базе данных.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="role">Роль.</param>
    private static User CreateUser(string? login = null, UserRole role = UserRole.User)
    {
        return User.Create(
            login ?? Guid.NewGuid().ToString(),
            new string('0', ColumnLengths.PasswordHashLength),
            role
        );
    }
}
