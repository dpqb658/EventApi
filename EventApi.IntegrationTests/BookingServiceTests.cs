using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using Xunit;

namespace EventApi.IntegrationTests;

[Collection("Database")]
public class BookingServiceTests(DatabaseHelper helper)
{
    private readonly ServiceHelper _serviceHelper = new(helper);

    /// <summary>
    /// Проверяет создание брони для существующего мероприятия.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldCreatePendingBooking_ForExistingEvent()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var user = await _serviceHelper.CreateUserAsync();

        // Act
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id, user.Id);

        // Assert
        Assert.NotEqual(Guid.Empty, booking.Id);
        Assert.Equal(eventItem.Id, booking.EventId);
        Assert.Equal(user.Id, booking.UserId);
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Null(booking.ProcessedAt);

        var loaded = await _serviceHelper.GetBookingAsync(booking.Id);
        Assert.NotNull(loaded);
        Assert.Equal(user.Id, loaded.UserId);
        Assert.Equal(BookingStatus.Pending, loaded.Status);
    }

    /// <summary>
    /// Проверяет, что у созданных броней для одного мероприятия уникальные Id и свободные места исчерпаны.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldCreateUniqueIds_ForMultipleBookings()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(2);

        // Act
        var booking1 = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var booking2 = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var bookingsCount = await _serviceHelper.CountBookingsAsync(eventItem.Id);
        Assert.NotEqual(booking1.Id, booking2.Id);
        Assert.Equal(eventItem.TotalSeats - 2, availableSeats);
        Assert.Equal(eventItem.TotalSeats, bookingsCount);
    }

    /// <summary>
    /// Проверяет, что бронь при отсутствии мест выбрасывает NoAvailableSeatsException.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowNoAvailableSeatsException_WhenCapacityReached()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(1);
        var user = await _serviceHelper.CreateUserAsync();
        await _serviceHelper.CreateBookingAsync(eventItem.Id, user.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);

        // Assert
        availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        await Assert.ThrowsAsync<NoAvailableSeatsException>(
            () => _serviceHelper.CreateBookingAsync(eventItem.Id, user.Id)
        );
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);
    }

    /// <summary>
    /// Проверяет защиту от овербукинга при конкурентном создании.
    /// Из 20 запросов на событие с n местами успешно выполняются n,
    /// остальные завершаются NoAvailableSeatsException.
    /// </summary>
    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public async Task CreateBooking_ShouldPreventOverbooking_WhenRequestsAreConcurrent(int totalSeats)
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(totalSeats);

        // Act
        var (bookings, errors) = await _serviceHelper.CreateBookingsConcurrentlyAsync(eventItem.Id, 20);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var bookingsCount = await _serviceHelper.CountBookingsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, bookings.Count);
        Assert.Equal(eventItem.TotalSeats, bookings.DistinctBy(b => b.Id).Count());
        Assert.Equal(eventItem.TotalSeats - bookings.Count, availableSeats);
        Assert.Equal(eventItem.TotalSeats, bookingsCount);
        Assert.Equal(20 - eventItem.TotalSeats, errors.Count);
        Assert.All(errors, e => Assert.IsType<NoAvailableSeatsException>(e));
    }

    /// <summary>
    /// Проверяет, что при конкурентном создании все записи создаются с уникальным Id.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldGenerateUniqueIds_WhenRequestsAreConcurrent()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();

        // Act
        var (bookings, errors) = await _serviceHelper.CreateBookingsConcurrentlyAsync(eventItem.Id, 10);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, bookings.Count);
        Assert.Equal(eventItem.TotalSeats, bookings.DistinctBy(b => b.Id).Count());
        Assert.Equal(eventItem.TotalSeats - bookings.Count, availableSeats);
        Assert.Empty(errors);
    }

    /// <summary>
    /// Проверяет, что при отмене брони количество свободных мест
    /// возвращается и можно снова создать бронь.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldSucceed_AfterPreviousBookingIsRejected()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(1);

        var rejectedBooking = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);

        await _serviceHelper.RejectBookingAsync(rejectedBooking.Id);
        availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, availableSeats);

        // Act
        var newBooking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Assert
        availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var bookingsCount = await _serviceHelper.CountBookingsAsync(eventItem.Id);
        Assert.NotEqual(rejectedBooking.Id, newBooking.Id);
        Assert.Equal(BookingStatus.Pending, newBooking.Status);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);
        Assert.Equal(eventItem.TotalSeats + 1, bookingsCount);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке создать бронь для мероприятия которое уже началось.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowEventAlreadyStartedException_WhenEventAlreadyStarted()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateStartedEventAsync();
        var user = await _serviceHelper.CreateUserAsync();

        // Act
        var exception = await Assert.ThrowsAsync<EventAlreadyStartedException>(
            () => _serviceHelper.CreateBookingAsync(eventItem.Id, user.Id)
        );

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(string.Format(ErrorMessages.EventAlreadyStarted, eventItem.Id), exception.Message);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что  при максимальном числе активных броней
    /// у пользователя выбрасывает BookingLimitExceededException.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowBookingLimitExceededException_WhenLimitReached()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var user = await _serviceHelper.CreateUserAsync();
        var existingEvent = await _serviceHelper.CreateEventAsync();
        await _serviceHelper.CreateBookingsConcurrentlyAsync(existingEvent.Id, BookingRules.MaxActiveBookings, user.Id);
        var newEvent = await _serviceHelper.CreateEventAsync();

        // Act
        await Assert.ThrowsAsync<BookingLimitExceededException>(
            () => _serviceHelper.CreateBookingAsync(newEvent.Id, user.Id)
        );

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(newEvent.Id);
        Assert.Equal(newEvent.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что отклонённые и отменённые брони не
    /// учитываются в максимальном числе активных броней.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldNotCountRejectedBookings_TowardLimit()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var user = await _serviceHelper.CreateUserAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking1 = await _serviceHelper.CreateBookingAsync(eventItem.Id, user.Id);
        var booking2 = await _serviceHelper.CreateBookingAsync(eventItem.Id, user.Id);

        // Act
        await _serviceHelper.RejectBookingAsync(booking1.Id);
        await _serviceHelper.CancelBookingAsync(booking2.Id, user.Id, user.Role);

        // Assert
        var activeBookings = await _serviceHelper.CountActiveBookingsAsync(user.Id);
        Assert.Equal(0, activeBookings);
    }

    /// <summary>
    /// Проверяет, что максимальное количество активных броней одного
    /// пользователя не мешает созданию броней других пользователей.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldAllowOtherUser_WhenFirstUserReachedLimit()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var firstUser = await _serviceHelper.CreateUserAsync();
        var secondUser = await _serviceHelper.CreateUserAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(BookingRules.MaxActiveBookings + 1);
        await _serviceHelper.CreateBookingsConcurrentlyAsync(eventItem.Id, BookingRules.MaxActiveBookings, firstUser.Id);

        // Act
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id, secondUser.Id);

        // Assert
        Assert.Equal(BookingStatus.Pending, booking.Status);
        Assert.Equal(secondUser.Id, booking.UserId);
    }

    /// <summary>
    /// Проверяет защиту от превышения максимального числа активных броней
    /// при конкурентном создании броней одним пользователем.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldEnforceUserLimit_WhenRequestsAreConcurrent()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var user = await _serviceHelper.CreateUserAsync();
        var attempts = BookingRules.MaxActiveBookings + 10;
        var eventItem = await _serviceHelper.CreateEventAsync(attempts);

        // Act
        var (bookings, errors) = await _serviceHelper.CreateBookingsConcurrentlyAsync(eventItem.Id, attempts, user.Id);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        var activeBookings = await _serviceHelper.CountActiveBookingsAsync(user.Id);
        Assert.Equal(BookingRules.MaxActiveBookings, bookings.Count);
        Assert.Equal(BookingRules.MaxActiveBookings, activeBookings);
        Assert.Equal(eventItem.TotalSeats - BookingRules.MaxActiveBookings, availableSeats);
        Assert.Equal(attempts - BookingRules.MaxActiveBookings, errors.Count);
        Assert.All(errors, e => Assert.IsType<BookingLimitExceededException>(e));
        Assert.All(errors, e => Assert.Equal(
            string.Format(ErrorMessages.BookingLimitExceeded, user.Id, BookingRules.MaxActiveBookings),
            e.Message
        ));
    }

    /// <summary>
    /// Проверяет, что создание брони для несуществующего
    /// пользователя выбрасывает NotFoundException.
    /// </summary>
    [Fact]
    public async Task CreateBooking_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var userId = Guid.NewGuid();

        // Act
        var exception = await Assert.ThrowsAsync<NotFoundException>(
            () => _serviceHelper.CreateBookingAsync(eventItem.Id, userId)
        );

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(string.Format(ErrorMessages.UserNotFound, userId), exception.Message);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что пользователь может отменить свою бронь.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldCancelOwnBooking_AndReleaseSeat()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Act
        await _serviceHelper.CancelBookingAsync(booking.Id, booking.UserId);

        // Assert
        var loaded = await _serviceHelper.GetBookingAsync(booking.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.NotNull(loaded);
        Assert.Equal(BookingStatus.Cancelled, loaded.Status);
        Assert.NotNull(loaded.ProcessedAt);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что администратор может отменить чужую бронь.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldAllowAdmin_ToCancelOthersBooking()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Act
        await _serviceHelper.CancelBookingAsync(booking.Id, Guid.NewGuid(), UserRole.Admin);

        // Assert
        var loaded = await _serviceHelper.GetBookingAsync(booking.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.NotNull(loaded);
        Assert.Equal(BookingStatus.Cancelled, loaded.Status);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке отменить чужую бронь.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldThrowForbiddenException_WhenUserIsNotOwner()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Act
        var exception = await Assert.ThrowsAsync<ForbiddenException>(
            () => _serviceHelper.CancelBookingAsync(booking.Id, Guid.NewGuid(), UserRole.User)
        );

        // Assert
        var loaded = await _serviceHelper.GetBookingAsync(booking.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.NotNull(loaded);
        Assert.Equal(BookingStatus.Pending, loaded.Status);
        Assert.Equal(eventItem.TotalSeats - 1, availableSeats);
        Assert.Equal(string.Format(ErrorMessages.BookingCancelForbidden, booking.Id), exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при повторной отмене брони.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldThrowBookingAlreadyCancelledException_WhenBookingIsCancelled()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        await _serviceHelper.CancelBookingAsync(booking.Id, booking.UserId);

        // Act
        await Assert.ThrowsAsync<BookingAlreadyCancelledException>(
            () => _serviceHelper.CancelBookingAsync(booking.Id, booking.UserId)
        );

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке отменить отклонённую бронь.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldThrowBookingAlreadyRejectedException_WhenBookingIsRejected()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        await _serviceHelper.RejectBookingAsync(booking.Id);
        var availableSeatsAfterReject = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(eventItem.TotalSeats, availableSeatsAfterReject);

        // Act
        await Assert.ThrowsAsync<BookingAlreadyRejectedException>(
            () => _serviceHelper.CancelBookingAsync(booking.Id, booking.UserId)
        );

        // Assert
        var loaded = await _serviceHelper.GetBookingAsync(booking.Id);
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.NotNull(loaded);
        Assert.Equal(BookingStatus.Rejected, loaded.Status);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
    }

    /// <summary>
    /// Проверяет, что после отмены брони место свободно и можно создать новую бронь.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldAllowNewBooking_AfterCancel()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync(1);
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        await _serviceHelper.CancelBookingAsync(booking.Id, booking.UserId);

        // Act
        var newBooking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Assert
        Assert.Equal(eventItem.Id, newBooking.EventId);
        Assert.Equal(BookingStatus.Pending, newBooking.Status);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при попытке отменить несуществующую бронь.
    /// </summary>
    [Fact]
    public async Task CancelBooking_ShouldThrowNotFoundException_WhenBookingDoesNotExist()
    {
        // Arrange
        await helper.ResetDatabaseAsync();

        // Act
        await Assert.ThrowsAsync<NotFoundException>(
            () => _serviceHelper.CancelBookingAsync(Guid.NewGuid(), Guid.NewGuid(), UserRole.User)
        );
    }

    /// <summary>
    /// Проверяет, что при параллельной отмене одной брони пользователем
    /// один запрос выполняется успешно, а все остальные завершаются ошибкой повторной отмены.
    /// </summary>
    /// <param name="attempts">Количество одновременных попыток.</param>
    [Theory]
    [InlineData(2)]
    [InlineData(20)]
    public async Task CancelBooking_ShouldCancelOnce_WhenRequestsAreConcurrent(int attempts)
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var booking = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        // Act
        var (succeeded, errors) = await _serviceHelper.CancelBookingsConcurrentlyAsync(booking.Id, attempts, booking.UserId);

        // Assert
        var availableSeats = await _serviceHelper.GetAvailableSeatsAsync(eventItem.Id);
        Assert.Equal(1, succeeded);
        Assert.Equal(eventItem.TotalSeats, availableSeats);
        Assert.Equal(attempts - 1, errors.Count);
        Assert.All(errors, e => Assert.IsType<BookingAlreadyCancelledException>(e));
    }
}
