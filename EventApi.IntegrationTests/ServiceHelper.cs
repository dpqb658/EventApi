using EventApi.Application.Services;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using EventApi.Infrastructure.DataAccess;
using EventApi.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EventApi.IntegrationTests;

public class ServiceHelper(DatabaseHelper database)
{
    /// <summary>
    /// Метод создаёт сервис бронирований на переданном контексте.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public static BookingService CreateBookingService(AppDbContext context)
    {
        return new BookingService(
            new TransactionManager(context),
            new EventRepository(context),
            new BookingRepository(context)
        );
    }

    /// <summary>
    /// Метод создаёт мероприятие с заданным количеством мест.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест мероприятия.</param>
    public async Task<Event> CreateEventAsync(int totalSeats = 10)
    {
        await using var context = database.CreateContext();
        var repository = new EventRepository(context);
        var eventItem = CreateEvent(totalSeats);
        await repository.AddAsync(eventItem);
        await repository.SaveChangesAsync();

        return eventItem;
    }

    /// <summary>
    /// Метод создаёт мероприятие с одной бронью напрямую через репозитории.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест мероприятия.</param>
    public async Task<(Event EventItem, Booking Booking)> CreateEventWithBookingAsync(int totalSeats = 10)
    {
        await using var context = database.CreateContext();
        var eventRepository = new EventRepository(context);
        var bookingRepository = new BookingRepository(context);

        var eventItem = CreateEvent(totalSeats);
        await eventRepository.AddAsync(eventItem);

        var booking = Booking.Create(eventItem.Id);
        await bookingRepository.AddAsync(booking);
        await eventRepository.SaveChangesAsync();

        return (eventItem, booking);
    }

    /// <summary>
    /// Метод создаёт бронь через сервис бронирований.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    public async Task<Booking> CreateBookingAsync(Guid eventId)
    {
        await using var context = database.CreateContext();
        return await CreateBookingService(context).CreateBookingAsync(eventId);
    }

    /// <summary>
    /// Метод подтверждает бронь через репозиторий.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    public async Task ConfirmBookingAsync(Guid bookingId)
    {
        await using var context = database.CreateContext();
        var repository = new BookingRepository(context);

        var booking = await repository.GetByIdAsync(bookingId);
        booking!.Confirm();

        await repository.UpdateAsync(booking);
        await repository.SaveChangesAsync();
    }

    /// <summary>
    /// Метод отклоняет бронь через репозиторий.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    public async Task RejectBookingAsync(Guid bookingId)
    {
        await using var context = database.CreateContext();
        var bookingRepository = new BookingRepository(context);
        var eventRepository = new EventRepository(context);

        var booking = await bookingRepository.GetByIdAsync(bookingId);
        booking!.Reject();

        await bookingRepository.UpdateAsync(booking);
        await eventRepository.ReleaseSeatsAsync(booking.EventId);
        await bookingRepository.SaveChangesAsync();
    }

    /// <summary>
    /// Метод возвращает бронь по идентификатору.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    public async Task<Booking?> GetBookingAsync(Guid bookingId)
    {
        await using var context = database.CreateContext();
        return await new BookingRepository(context).GetByIdAsync(bookingId);
    }

    /// <summary>
    /// Метод возвращает количество свободных мест мероприятия.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    public async Task<int> GetAvailableSeatsAsync(Guid eventId)
    {
        await using var context = database.CreateContext();
        return await context.Events
            .AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => e.AvailableSeats)
            .SingleAsync();
    }

    /// <summary>
    /// Метод возвращает количество обработанных броней мероприятия.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    public async Task<int> CountBookingsAsync(Guid eventId)
    {
        await using var context = database.CreateContext();
        return await context.Bookings
            .AsNoTracking()
            .CountAsync(b => b.EventId == eventId);
    }

    /// <summary>
    /// Метод параллельно выполняет указанное число попыток создания брони:
    /// каждая попытка открывает собственный контекст и соединение,
    /// как независимый экземпляр приложения. Попытки без свободных мест
    /// завершаются NoAvailableSeatsException.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="attempts">Число одновременных попыток.</param>
    public async Task<List<Booking>> CreateBookingsConcurrentlyAsync(Guid eventId, int attempts)
    {
        var tasks = Enumerable.Range(0, attempts)
            .Select(_ => Task.Run(async () =>
            {
                await using var context = database.CreateContext();
                return await CreateBookingService(context).CreateBookingAsync(eventId);
            }))
            .ToList();

        var bookings = new List<Booking>();
        foreach (var task in tasks)
        {
            try
            {
                bookings.Add(await task);
            }
            catch (NoAvailableSeatsException) { }
        }

        return bookings;
    }

    /// <summary>
    /// Метод создаёт мероприятие с тестовыми данными.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест мероприятия.</param>
    private Event CreateEvent(int totalSeats)
    {
        return Event.Create(
            "Заголовок",
            null,
            database.BaseDate,
            database.BaseDate.AddHours(2),
            totalSeats
        );
    }
}
