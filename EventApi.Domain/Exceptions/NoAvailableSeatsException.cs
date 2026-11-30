using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда нет свободных мест.
/// </summary>
/// <param name="message">Сообщение об ошибке.</param>
public sealed class NoAvailableSeatsException(string message = ErrorMessages.NoAvailableSeatsError) : Exception(message)
{
}