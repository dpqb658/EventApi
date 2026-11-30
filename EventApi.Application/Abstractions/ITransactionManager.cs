namespace EventApi.Application.Abstractions;

/// <summary>
/// Интерфейс для управления жизненным циклом транзакции.
/// </summary>
public interface ITransactionManager : IAsyncDisposable
{
    /// <summary>
    /// Метод начинает транзакцию.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task BeginTransactionAsync(CancellationToken ct = default);

    /// <summary>
    /// Метод фиксирует транзакцию.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task CommitAsync(CancellationToken ct = default);
}
