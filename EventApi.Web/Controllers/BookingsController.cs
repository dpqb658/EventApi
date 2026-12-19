using EventApi.Application.DTOs;
using EventApi.Application.Services;
using EventApi.Domain.Entities;
using EventApi.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventApi.Web.Controllers;

/// <summary>
/// Контроллер для управления бронированиями.
/// </summary>
[Authorize]
[ApiController]
[Route("/")]
public class BookingsController(IBookingService bookingService) : ControllerBase
{
    private readonly IBookingService _bookingService = bookingService;

    /// <summary>
    /// Метод создаёт бронь для пользователя на мероприятие и возвращает её для последующей проверки статуса.
    /// </summary>
    [HttpPost("events/{id:guid}/book")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BookingResponse>> Create(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        var booking = await _bookingService.CreateBookingAsync(id, userId.Value, ct);
        var response = MapToResponse(booking);

        return AcceptedAtAction(
            nameof(GetById),
            new { id = booking.Id },
            response
        );
    }

    /// <summary>
    /// Метод возвращает текущее состояние брони.
    /// </summary>
    [HttpGet("bookings/{id:guid}")]
    [ProducesResponseType(typeof(BookingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<BookingResponse>> GetById(Guid id, CancellationToken ct)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id, ct);

        return Ok(MapToResponse(booking));
    }

    /// <summary>
    /// Метод отменяет бронь пользователя и возвращает занятое место.
    /// </summary>
    [HttpDelete("bookings/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var role = User.GetRole();

        if (userId is null || role is null)
        {
            return Unauthorized();
        }

        await _bookingService.CancelBookingAsync(id, userId.Value, role.Value, ct);

        return NoContent();
    }

    /// <summary>
    /// Преобразует Booking в BookingResponse для ответа.
    /// </summary>
    /// <param name="booking">Бронь.</param>
    /// <returns></returns>
    private static BookingResponse MapToResponse(Booking booking) => new()
    {
        Id = booking.Id,
        EventId = booking.EventId,
        UserId = booking.UserId,
        Status = booking.Status,
        CreatedAt = booking.CreatedAt,
        ProcessedAt = booking.ProcessedAt
    };
}
