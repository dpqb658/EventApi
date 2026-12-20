using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда превышено максимальное количество активных броней у пользователя.
/// </summary>
/// <param name="userId">Идентификатор пользователя.</param>
/// <param name="limit">Максимальное количество активных броней.</param>
public sealed class BookingLimitExceededException(Guid userId, int limit) : Exception(string.Format(ErrorMessages.BookingLimitExceeded, userId, limit))
{
}
