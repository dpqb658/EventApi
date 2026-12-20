using EventApi.Application.Services;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using EventApi.Infrastructure.DataAccess;
using EventApi.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace EventApi.IntegrationTests;

public class ServiceHelper(DatabaseHelper database)
{
    /// <summary>
    /// Метод создаёт сервис броней на переданном контексте.
    /// </summary>
    /// <param name="context">Контекст базы данных.</param>
    public static BookingService CreateBookingService(AppDbContext context)
    {
        return new BookingService(
            new TransactionManager(context),
            new EventRepository(context),
            new BookingRepository(context),
            new UserRepository(context),
            NullLogger<BookingService>.Instance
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
        var userRepository = new UserRepository(context);

        var eventItem = CreateEvent(totalSeats);
        await eventRepository.AddAsync(eventItem);

        var user = CreateUser();
        await userRepository.AddAsync(user);

        var booking = Booking.Create(eventItem.Id, user.Id);
        await bookingRepository.AddAsync(booking);
        await eventRepository.SaveChangesAsync();

        return (eventItem, booking);
    }

    /// <summary>
    /// Метод создаёт пользователя с заданной ролью.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="role">Роль.</param>
    public async Task<User> CreateUserAsync(string? login = null, UserRole role = UserRole.User)
    {
        await using var context = database.CreateContext();
        var userRepository = new UserRepository(context);

        var user = CreateUser(login, role);
        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        return user;
    }

    /// <summary>
    /// Метод создаёт мероприятие которое уже началось, но ещё не закончилось.
    /// </summary>
    public async Task<Event> CreateStartedEventAsync()
    {
        await using var context = database.CreateContext();
        var repository = new EventRepository(context);

        var eventItem = Event.Create(
            "Заголовок",
            null,
            database.BaseDate.AddHours(-1),
            database.BaseDate.AddHours(1),
            10
        );
        await repository.AddAsync(eventItem);
        await repository.SaveChangesAsync();

        return eventItem;
    }

    /// <summary>
    /// Метод создаёт бронь через сервис броней.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    public async Task<Booking> CreateBookingAsync(Guid eventId, Guid? userId = null)
    {
        userId ??= (await CreateUserAsync()).Id;
        await using var context = database.CreateContext();
        return await CreateBookingService(context).CreateBookingAsync(eventId, userId.Value);
    }

    /// <summary>
    /// Метод возвращает количество активных броней пользователя.
    /// </summary>
    /// <param name="userId">Идентификатор пользователя.</param>
    public async Task<int> CountActiveBookingsAsync(Guid userId)
    {
        await using var context = database.CreateContext();
        return await new BookingRepository(context).CountActiveByUserAsync(userId);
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
    /// Метод отменяет бронь через сервис броней.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    /// <param name="role">Роль пользователя.</param>
    public async Task CancelBookingAsync(Guid bookingId, Guid userId, UserRole role = UserRole.User)
    {
        await using var context = database.CreateContext();
        await CreateBookingService(context).CancelBookingAsync(bookingId, userId, role);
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
    /// Метод параллельно выполняет указанное количество попыток создания брони:
    /// каждая попытка открывает собственный контекст и соединение,
    /// как независимый экземпляр приложения. Без идентификатора пользователя
    /// каждая попытка идёт от своего пользователя. Попытки без свободных мест
    /// или с превышенным максимальным количеством активных броней завершаются соответствующим исключением,
    /// которое попадает в список ошибок результата.
    /// </summary>
    /// <param name="eventId">Идентификатор мероприятия.</param>
    /// <param name="attempts">Количество одновременных попыток.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    public async Task<(List<Booking> Bookings, List<Exception> Errors)> CreateBookingsConcurrentlyAsync(Guid eventId, int attempts, Guid? userId = null)
    {
        var tasks = Enumerable.Range(0, attempts)
            .Select(_ => Task.Run(async () =>
            {
                var attemptUserId = userId ?? (await CreateUserAsync()).Id;
                await using var context = database.CreateContext();
                return await CreateBookingService(context).CreateBookingAsync(eventId, attemptUserId);
            }))
            .ToList();

        var bookings = new List<Booking>();
        var errors = new List<Exception>();
        foreach (var task in tasks)
        {
            try
            {
                bookings.Add(await task);
            }
            catch (NoAvailableSeatsException exception)
            {
                errors.Add(exception);
            }
            catch (BookingLimitExceededException exception)
            {
                errors.Add(exception);
            }
        }

        return (bookings, errors);
    }

    /// <summary>
    /// Метод параллельно выполняет указанное количество попыток отмены брони:
    /// каждая попытка открывает собственный контекст и соединение,
    /// как независимый экземпляр приложения. Попытки отменить уже отменённую
    /// бронь завершаются исключением, которое попадает в список ошибок результата.
    /// </summary>
    /// <param name="bookingId">Идентификатор брони.</param>
    /// <param name="attempts">Количество одновременных попыток.</param>
    /// <param name="userId">Идентификатор пользователя.</param>
    public async Task<(int Succeeded, List<Exception> Errors)> CancelBookingsConcurrentlyAsync(Guid bookingId, int attempts, Guid userId)
    {
        var tasks = Enumerable.Range(0, attempts)
            .Select(_ => Task.Run(async () =>
            {
                await using var context = database.CreateContext();
                await CreateBookingService(context).CancelBookingAsync(bookingId, userId, UserRole.User);
            }))
            .ToList();

        var succeeded = 0;
        var errors = new List<Exception>();
        foreach (var task in tasks)
        {
            try
            {
                await task;
                succeeded++;
            }
            catch (BookingAlreadyCancelledException exception)
            {
                errors.Add(exception);
            }
        }

        return (succeeded, errors);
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
            database.BaseDate.AddDays(1),
            database.BaseDate.AddDays(1).AddHours(2),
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
            new string('a', ColumnLengths.PasswordHashLength),
            role
        );
    }
}
