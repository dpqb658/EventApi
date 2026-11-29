using EventApi.Application.Abstractions;
using EventApi.Application.DTOs;
using EventApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventApi.Infrastructure.DataAccess.Repositories;

/// <summary>
/// Репозиторий для работы с мероприятиями.
/// </summary>
/// <param name="context">Контекст базы данных приложения.</param>
public sealed class EventRepository(AppDbContext context) : IEventRepository
{
    private readonly AppDbContext _context = context;

    /// <inheritdoc/>
    public async Task<Event?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    /// <inheritdoc/>
    public async Task<PaginatedResult<Event>> GetListAsync(string? title, DateTime? from, DateTime? to, int page, int pageSize, CancellationToken ct = default)
    {
        IQueryable<Event> query = _context.Events.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(e => EF.Functions.ILike(e.Title, $"%{title}%"));
        }

        if (from.HasValue)
        {
            query = query.Where(e => e.StartAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(e => e.EndAt <= to.Value);
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.StartAt)
            .ThenBy(e => e.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        return new PaginatedResult<Event>
        {
            Items = items.AsReadOnly(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    /// <inheritdoc/>
    public async Task AddAsync(Event eventItem, CancellationToken ct = default)
    {
        await _context.Events.AddAsync(eventItem, ct);
    }

    /// <inheritdoc/>
    public Task UpdateAsync(Event eventItem, CancellationToken ct = default)
    {
        var local = _context.Events.Local.FirstOrDefault(e => e.Id == eventItem.Id);

        if (local is not null)
        {
            _context.Entry(local).CurrentValues.SetValues(eventItem);
        }
        else
        {
            _context.Events.Update(eventItem);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task DeleteAsync(Event eventItem, CancellationToken ct = default)
    {
        var local = _context.Events.Local.FirstOrDefault(e => e.Id == eventItem.Id);

        _context.Events.Remove(local ?? eventItem);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public async Task<bool> ReserveSeatsAsync(Guid eventId, CancellationToken ct = default)
    {
        var reserved = await _context.Events
            .Where(e => e.Id == eventId && e.AvailableSeats > 0)
            .ExecuteUpdateAsync(
                setter => setter.SetProperty(e => e.AvailableSeats, e => e.AvailableSeats - 1),
                ct
            );

        return reserved > 0;
    }

    /// <inheritdoc/>
    public async Task<bool> ReleaseSeatsAsync(Guid eventId, CancellationToken ct = default)
    {
        var released = await _context.Events
            .Where(e => e.Id == eventId && e.AvailableSeats < e.TotalSeats)
            .ExecuteUpdateAsync(
                setter => setter.SetProperty(e => e.AvailableSeats, e => e.AvailableSeats + 1),
                ct
            );

        return released > 0;
    }

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}
