using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда мероприятие уже началось.
/// </summary>
/// <param name="eventId">Идентификатор мероприятия.</param>
public sealed class EventAlreadyStartedException(Guid eventId) : Exception(string.Format(ErrorMessages.EventAlreadyStarted, eventId))
{
}
