using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда бронь была отменена ранее.
/// </summary>
/// <param name="bookingId">Идентификатор брони.</param>
public sealed class BookingAlreadyCancelledException(Guid bookingId) : Exception(string.Format(ErrorMessages.BookingAlreadyCancelled, bookingId))
{
}
