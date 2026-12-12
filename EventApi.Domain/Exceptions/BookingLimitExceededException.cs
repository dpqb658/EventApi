using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда превышен лимит активных броней у пользователя.
/// </summary>
/// <param name="userId">Идентификатор пользователя.</param>
/// <param name="limit">Максимальное число активных броней.</param>
public sealed class BookingLimitExceededException(Guid userId, int limit) : Exception(string.Format(ErrorMessages.BookingLimitExceeded, userId, limit))
{
}
