using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда нет свободных мест.
/// </summary>
/// <param name="eventId">Идентификатор мероприятия.</param>
public sealed class NoAvailableSeatsException(Guid eventId) : Exception(string.Format(ErrorMessages.NoAvailableSeatsError, eventId))
{
}
