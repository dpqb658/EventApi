using EventApi.Domain.Constants;

namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда бронь была отклонена ранее.
/// </summary>
/// <param name="bookingId">Идентификатор брони.</param>
public sealed class BookingAlreadyRejectedException(Guid bookingId) : Exception(string.Format(ErrorMessages.BookingAlreadyRejected, bookingId))
{
}
