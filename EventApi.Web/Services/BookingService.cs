using EventApi.DataAccess;
using EventApi.DataAccess.Repositories;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;

namespace EventApi.Services;

/// <summary>
/// Сервис для управления бронированиями.
/// </summary>
public class BookingService(AppDbContext context, IEventRepository eventRepository, IBookingRepository bookingRepository) : IBookingService
{
    private readonly AppDbContext _context = context;
    private readonly IEventRepository _eventRepository = eventRepository;
    private readonly IBookingRepository _bookingRepository = bookingRepository;

    /// <inheritdoc/>
    public async Task<Booking> CreateBookingAsync(Guid eventId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (await _eventRepository.GetByIdAsync(eventId, ct) is null)
        {
            throw new NotFoundException(string.Format(ErrorMessages.EventNotFound, eventId));
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(ct);
        if (!await _eventRepository.ReserveSeatsAsync(eventId, ct))
        {
            throw new NoAvailableSeatsException();
        }

        var booking = Booking.Create(eventId);
        await _bookingRepository.AddAsync(booking, ct);
        await _bookingRepository.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);

        return booking;
    }

    /// <inheritdoc/>
    public async Task<Booking> GetBookingByIdAsync(Guid bookingId, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var booking = await _bookingRepository.GetByIdAsync(bookingId, ct);

        return booking is null
            ? throw new NotFoundException(string.Format(ErrorMessages.BookingNotFound, bookingId))
            : booking;
    }
}
