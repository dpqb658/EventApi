using EventApi.Domain.Entities;

namespace EventApi.Application.Abstractions;

/// <summary>
/// Интерфейс репозитория для работы с пользователями.
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Метод возвращает пользователя по логину.
    /// </summary>
    /// <param name="login">Логин.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<User?> GetByLoginAsync(string login, CancellationToken ct = default);

    /// <summary>
    /// Метод возвращает пользователя по Id с блокировкой до конца текущей транзакции.
    /// </summary>
    /// <param name="id">Уникальный идентификатор.</param>
    /// <param name="ct">Токен отмены.</param>
    Task<User?> LockAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Метод добавляет пользователя.
    /// </summary>
    /// <param name="user">Пользователь.</param>
    /// <param name="ct">Токен отмены.</param>
    Task AddAsync(User user, CancellationToken ct = default);

    /// <summary>
    /// Метод сохраняет изменения в базе данных.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
