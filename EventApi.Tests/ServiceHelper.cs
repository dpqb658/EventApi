using EventApi.Application.Abstractions;
using EventApi.Application.Services;
using EventApi.Domain.Entities;
using EventApi.Infrastructure.DataAccess;
using EventApi.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace EventApi.Tests;

public class ServiceHelper : IAsyncDisposable
{
    private static readonly DateTime BaseDate = DateTime.UtcNow;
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
        services.AddDbContext<AppDbContext>(options => options
            .UseInMemoryDatabase(dbName)
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));
        services.AddScoped<ITransactionManager, TransactionManager>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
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
    /// Метод создаёт мероприятие с заданным количеством мест.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест.</param>
    public async Task<Event> CreateEventAsync(int totalSeats = 10)
    {
        using var scope = CreateScope();
        var eventService = scope.ServiceProvider.GetRequiredService<IEventService>();

        return await eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(2),
            totalSeats
        );
    }

    /// <summary>
    /// Метод создаёт мероприятие с одной бронью.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест.</param>
    public async Task<Booking> CreatePendingBookingAsync(int totalSeats = 10)
    {
        using var scope = CreateScope();
        var eventRepository = scope.ServiceProvider.GetRequiredService<IEventRepository>();
        var bookingRepository = scope.ServiceProvider.GetRequiredService<IBookingRepository>();

        var eventItem = Event.Create(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(2),
            totalSeats
        );
        await eventRepository.AddAsync(eventItem);

        var booking = Booking.Create(eventItem.Id);
        await bookingRepository.AddAsync(booking);

        await eventRepository.SaveChangesAsync();
        return booking;
    }

    /// <summary>
    /// Метод читает бронь из базы в отдельном scope.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    public async Task<Booking?> GetBookingAsync(Guid bookingId)
    {
        using var scope = CreateScope();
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
}
