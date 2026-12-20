using EventApi.Application.Abstractions;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;
using Microsoft.Extensions.Logging;

namespace EventApi.Application.Services;

/// <summary>
/// Сервис для управления бронями.
/// </summary>
public class BookingService(ITransactionManager transactionManager, IEventRepository eventRepository, IBookingRepository bookingRepository, IUserRepository userRepository, ILogger<BookingService> logger) : IBookingService
{
    private readonly ITransactionManager _transactionManager = transactionManager;
    private readonly IEventRepository _eventRepository = eventRepository;
    private readonly IBookingRepository _bookingRepository = bookingRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ILogger<BookingService> _logger = logger;

    /// <inheritdoc/>
    public async Task<Booking> CreateBookingAsync(Guid eventId, Guid userId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var eventItem = await _eventRepository.GetByIdAsync(eventId, ct)
            ?? throw new NotFoundException(ErrorMessages.EventNotFound, eventId);

        if (eventItem.StartAt <= DateTime.UtcNow)
        {
            throw new EventAlreadyStartedException(eventId);
        }

        await EnsureWithinLimitAsync(userId, ct);

        await _transactionManager.BeginTransactionAsync(ct);

        if (await _userRepository.LockAsync(userId, ct) is null)
        {
            throw new NotFoundException(ErrorMessages.UserNotFound, userId);
        }

        await EnsureWithinLimitAsync(userId, ct);

        if (!await _eventRepository.ReserveSeatsAsync(eventId, ct))
        {
            throw new NoAvailableSeatsException(eventId);
        }

        var booking = Booking.Create(eventId, userId);
        await _bookingRepository.AddAsync(booking, ct);
        await _bookingRepository.SaveChangesAsync(ct);
        await _transactionManager.CommitAsync(ct);

        return booking;
    }

    /// <inheritdoc/>
    public async Task CancelBookingAsync(Guid bookingId, Guid userId, UserRole role, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var booking = await _bookingRepository.GetByIdAsync(bookingId, ct)
            ?? throw new NotFoundException(ErrorMessages.BookingNotFound, bookingId);

        EnsureCanBeCancelled(booking, userId, role);

        await _transactionManager.BeginTransactionAsync(ct);

        var lockedBooking = await _bookingRepository.LockAsync(bookingId, ct)
            ?? throw new NotFoundException(ErrorMessages.BookingNotFound, bookingId);

        EnsureCanBeCancelled(lockedBooking, userId, role);

        var heldSeat = lockedBooking.Status is BookingStatus.Pending or BookingStatus.Confirmed;
        lockedBooking.Cancel();
        await _bookingRepository.UpdateAsync(lockedBooking, ct);

        if (heldSeat && !await _eventRepository.ReleaseSeatsAsync(lockedBooking.EventId, ct))
        {
            _logger.LogWarning(ErrorMessages.SeatReleaseError, lockedBooking.EventId);
        }

        await _bookingRepository.SaveChangesAsync(ct);
        await _transactionManager.CommitAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Booking> GetBookingByIdAsync(Guid bookingId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var booking = await _bookingRepository.GetByIdAsync(bookingId, ct);

        return booking is null
            ? throw new NotFoundException(ErrorMessages.BookingNotFound, bookingId)
            : booking;
    }

    /// <summary>
    /// Метод проверяет, что у пользователя не превышено максимальное количество активных броней.
    /// </summary>
    /// <param name="userId">Уникальный идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <exception cref="BookingLimitExceededException">Превышено максимальное количество активных броней.</exception>
    private async Task EnsureWithinLimitAsync(Guid userId, CancellationToken ct)
    {
        if (await _bookingRepository.CountActiveByUserAsync(userId, ct) >= BookingRules.MaxActiveBookings)
        {
            throw new BookingLimitExceededException(userId, BookingRules.MaxActiveBookings);
        }
    }

    /// <summary>
    /// Метод проверяет, что бронь можно отменить.
    /// </summary>
    /// <param name="booking">Бронь.</param>
    /// <param name="userId">Уникальный идентификатор пользователя.</param>
    /// <param name="role">Роль пользователя.</param>
    /// <exception cref="ForbiddenException">Бронь принадлежит другому пользователю.</exception>
    /// <exception cref="BookingAlreadyCancelledException">Бронь уже отменена.</exception>
    /// <exception cref="BookingAlreadyRejectedException">Бронь уже отклонена.</exception>
    private static void EnsureCanBeCancelled(Booking booking, Guid userId, UserRole role)
    {
        if (booking.UserId != userId && role != UserRole.Admin)
        {
            throw new ForbiddenException(ErrorMessages.BookingCancelForbidden, booking.Id);
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            throw new BookingAlreadyCancelledException(booking.Id);
        }

        if (booking.Status == BookingStatus.Rejected)
        {
            throw new BookingAlreadyRejectedException(booking.Id);
        }
    }
}
