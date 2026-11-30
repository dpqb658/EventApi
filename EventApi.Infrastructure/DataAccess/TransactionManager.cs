using EventApi.Application.Abstractions;
using Microsoft.EntityFrameworkCore.Storage;

namespace EventApi.Infrastructure.DataAccess;

/// <summary>
/// Реализация ITransactionManager над контекстом базы данных приложения.
/// </summary>
/// <param name="context">Контекст базы данных приложения.</param>
public sealed class TransactionManager(AppDbContext context) : ITransactionManager
{
    private IDbContextTransaction? _transaction;

    /// <inheritdoc/>
    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        _transaction = await context.Database.BeginTransactionAsync(ct);
    }

    /// <inheritdoc/>
    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.CommitAsync(ct);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    /// <summary>
    /// Откатывает незакоммиченную транзакцию при освобождении.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_transaction is null)
        {
            return;
        }

        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
