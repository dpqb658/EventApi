using EventApi.Application.Abstractions;
using EventApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventApi.Infrastructure.DataAccess.Repositories;

/// <summary>
/// Репозиторий для работы с бронированиями.
/// </summary>
/// <param name="context">Контекст базы данных приложения.</param>
public sealed class BookingRepository(AppDbContext context) : IBookingRepository
{
    private readonly AppDbContext _context = context;

    /// <inheritdoc/>
    public async Task<Booking?> GetByIdAsync(Guid bookingId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == bookingId, ct);
    }

    /// <inheritdoc/>
    public async Task<List<Guid>> GetPendingBookingIdsAsync(CancellationToken ct = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.Status == BookingStatus.Pending)
            .Select(b => b.Id)
            .ToListAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<Booking?> LockAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Bookings
            .FromSqlRaw(
                """
                SELECT *
                  FROM bookings
                 WHERE id = {0} FOR UPDATE
                """, id)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<int> CountActiveByUserAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .CountAsync(b => b.UserId == userId && (
                b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed
            ), ct);
    }

    /// <inheritdoc/>
    public async Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        await _context.Bookings.AddAsync(booking, ct);
    }

    /// <inheritdoc/>
    public Task UpdateAsync(Booking booking, CancellationToken ct = default)
    {
        var local = _context.Bookings.Local.FirstOrDefault(x => x.Id == booking.Id);

        if (local is not null)
        {
            _context.Entry(local).CurrentValues.SetValues(booking);
        }
        else
        {
            _context.Bookings.Update(booking);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}
