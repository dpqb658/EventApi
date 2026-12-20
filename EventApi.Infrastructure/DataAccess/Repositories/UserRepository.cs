using EventApi.Application.Abstractions;
using EventApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventApi.Infrastructure.DataAccess.Repositories;

/// <summary>
/// Репозиторий для работы с пользователями.
/// </summary>
/// <param name="context">Контекст базы данных приложения.</param>
public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    private readonly AppDbContext _context = context;

    /// <inheritdoc/>
    public async Task<User?> GetByLoginAsync(string login, CancellationToken ct = default)
    {
        var normalizedLogin = (login ?? string.Empty).ToLower();

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Login.ToLower() == normalizedLogin, ct);
    }

    /// <inheritdoc/>
    public async Task<User?> LockAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Users
            .FromSqlRaw(
                """
                SELECT *
                  FROM users
                 WHERE id = {0} FOR UPDATE
                """, id)
            .AsNoTracking()
            .FirstOrDefaultAsync(ct);
    }

    /// <inheritdoc/>
    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        await _context.Users.AddAsync(user, ct);
    }

    /// <inheritdoc/>
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _context.SaveChangesAsync(ct);
    }
}
