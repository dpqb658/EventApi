using EventApi.Domain.Entities;
using EventApi.Infrastructure.DataAccess.Repositories;
using Xunit;

namespace EventApi.IntegrationTests;

[Collection("Database")]
public class BookingRepositoryTests(DatabaseHelper helper)
{
    private readonly ServiceHelper _serviceHelper = new(helper);

    /// <summary>
    /// Проверяет сохранение брони через репозиторий.
    /// </summary>
    [Fact]
    public async Task AddAsync_ShouldPersistBooking()
    {
        // Arrange
        await helper.ResetDatabaseAsync();

        // Act
        var (eventItem, booking) = await _serviceHelper.CreateEventWithBookingAsync();

        // Assert
        await using var verifyContext = helper.CreateContext();
        var loaded = await new BookingRepository(verifyContext).GetByIdAsync(booking.Id);

        Assert.NotNull(loaded);
        Assert.Equal(booking.Id, loaded.Id);
        Assert.Equal(eventItem.Id, loaded.EventId);
        Assert.Equal(BookingStatus.Pending, loaded.Status);
        Assert.Null(loaded.ProcessedAt);
        Assert.NotEqual(default, loaded.CreatedAt);
    }

    /// <summary>
    /// Проверяет получение брони по идентификатору.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_ShouldReturnExistingBooking()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var (eventItem, booking) = await _serviceHelper.CreateEventWithBookingAsync();

        // Act
        await using var actContext = helper.CreateContext();
        var loaded = await new BookingRepository(actContext).GetByIdAsync(booking.Id);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(booking.Id, loaded.Id);
        Assert.Equal(eventItem.Id, loaded.EventId);
        Assert.Equal(BookingStatus.Pending, loaded.Status);
    }

    /// <summary>
    /// Проверяет, что возвращается null, если бронь не существует.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenBookingDoesNotExist()
    {
        // Arrange
        await helper.ResetDatabaseAsync();

        // Act
        await using var context = helper.CreateContext();
        var loaded = await new BookingRepository(context).GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(loaded);
    }

    /// <summary>
    /// Проверяет, что смена статуса сохраняется в базе данных.
    /// </summary>
    [Fact]
    public async Task UpdateAsync_ShouldPersistDetachedStatusChange()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var (_, booking) = await _serviceHelper.CreateEventWithBookingAsync();

        await using var actContext = helper.CreateContext();
        var repository = new BookingRepository(actContext);
        var tracked = await repository.GetByIdAsync(booking.Id);
        Assert.NotNull(tracked);

        // Act
        tracked.Confirm();
        await repository.UpdateAsync(tracked);
        await repository.SaveChangesAsync();

        // Assert
        await using var verifyContext = helper.CreateContext();
        var loaded = await new BookingRepository(verifyContext).GetByIdAsync(booking.Id);
        Assert.NotNull(loaded);
        Assert.Equal(BookingStatus.Confirmed, loaded.Status);
        Assert.NotNull(loaded.ProcessedAt);
    }

    /// <summary>
    /// Проверяет, что метод GetPendingBookingIdsAsync возвращает
    /// идентификаторы броней только в статусе Pending.
    /// </summary>
    [Fact]
    public async Task GetPendingBookingIdsAsync_ShouldReturnOnlyPendingIds()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var pending = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var confirmed = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var rejected = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        await _serviceHelper.ConfirmBookingAsync(confirmed.Id);
        await _serviceHelper.RejectBookingAsync(rejected.Id);

        // Act
        await using var actContext = helper.CreateContext();
        var pendingIds = await new BookingRepository(actContext).GetPendingBookingIdsAsync();

        // Assert
        var pendingId = Assert.Single(pendingIds);
        Assert.Equal(pending.Id, pendingId);
    }

    /// <summary>
    /// Проверяет, что метод GetPendingBookingIdsAsync возвращает
    /// пустой список, когда броней в статусе Pending нет.
    /// </summary>
    [Fact]
    public async Task GetPendingBookingIdsAsync_ShouldReturnEmpty_WhenNoPendingBookings()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var eventItem = await _serviceHelper.CreateEventAsync();
        var confirmed = await _serviceHelper.CreateBookingAsync(eventItem.Id);
        var rejected = await _serviceHelper.CreateBookingAsync(eventItem.Id);

        await _serviceHelper.ConfirmBookingAsync(confirmed.Id);
        await _serviceHelper.RejectBookingAsync(rejected.Id);

        // Act
        await using var actContext = helper.CreateContext();
        var pendingIds = await new BookingRepository(actContext).GetPendingBookingIdsAsync();

        // Assert
        Assert.Empty(pendingIds);
    }
}
