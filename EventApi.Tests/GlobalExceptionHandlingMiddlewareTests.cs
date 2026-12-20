using EventApi.Domain.Constants;
using EventApi.Domain.Exceptions;
using EventApi.Middleware;
using EventApi.Middleware.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net.Mime;
using System.Text.Json;
using Xunit;

namespace EventApi.Tests;

public class GlobalExceptionHandlingMiddlewareTests
{
    /// <summary>
    /// Проверяет, что при возникновении исключения валидации middleware
    /// возвращает код ответа: 400, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn400_WhenValidationExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => throw new ValidationException(ValidationMessages.TitleRequired));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.Validation, response.Type);
        Assert.Equal(ProblemDetailsTitles.Validation, response.Title);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(ValidationMessages.TitleRequired, response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда запрошенная запись не найдена,
    /// middleware возвращает код ответа: 404, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn404_WhenNotFoundExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var id = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new NotFoundException(ErrorMessages.EventNotFound, id));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.NotFound, response.Type);
        Assert.Equal(ProblemDetailsTitles.NotFound, response.Title);
        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(string.Format(ErrorMessages.EventNotFound, id), response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда нет свободных мест на мероприятии,
    /// middleware возвращает код ответа: 409, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn409_WhenNoAvailableSeatsExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var eventId = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new NoAvailableSeatsException(eventId));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.NoAvailableSeats, response.Type);
        Assert.Equal(ProblemDetailsTitles.NoAvailableSeats, response.Title);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(string.Format(ErrorMessages.NoAvailableSeatsError, eventId), response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда нет прав на операцию
    /// middleware возвращает код ответа: 403, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn403_WhenForbiddenExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var bookingId = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new ForbiddenException(ErrorMessages.BookingCancelForbidden, bookingId));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.Forbidden, response.Type);
        Assert.Equal(ProblemDetailsTitles.Forbidden, response.Title);
        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(string.Format(ErrorMessages.BookingCancelForbidden, bookingId), response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда мероприятие уже началось
    /// middleware возвращает код ответа: 400, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn400_WhenEventAlreadyStartedExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var eventId = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new EventAlreadyStartedException(eventId));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.EventAlreadyStarted, response.Type);
        Assert.Equal(ProblemDetailsTitles.EventAlreadyStarted, response.Title);
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(string.Format(ErrorMessages.EventAlreadyStarted, eventId), response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда превышен лимит активных броней
    /// middleware возвращает код ответа: 409, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn409_WhenBookingLimitExceededExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var userId = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new BookingLimitExceededException(userId, BookingRules.MaxActiveBookings));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.BookingLimitExceeded, response.Type);
        Assert.Equal(ProblemDetailsTitles.BookingLimitExceeded, response.Title);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(
            string.Format(ErrorMessages.BookingLimitExceeded, userId, BookingRules.MaxActiveBookings),
            response.Detail
        );
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда бронь отменяется повторно
    /// middleware возвращает код ответа: 409, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn409_WhenBookingAlreadyCancelledExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var bookingId = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new BookingAlreadyCancelledException(bookingId));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.BookingAlreadyCancelled, response.Type);
        Assert.Equal(ProblemDetailsTitles.BookingAlreadyCancelled, response.Title);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(string.Format(ErrorMessages.BookingAlreadyCancelled, bookingId), response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении исключения, когда отменяется отклонённая бронь
    /// middleware возвращает код ответа: 409, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn409_WhenBookingAlreadyRejectedExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var bookingId = Guid.NewGuid();
        var middleware = CreateMiddleware(_ => throw new BookingAlreadyRejectedException(bookingId));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.BookingAlreadyRejected, response.Type);
        Assert.Equal(ProblemDetailsTitles.BookingAlreadyRejected, response.Title);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(string.Format(ErrorMessages.BookingAlreadyRejected, bookingId), response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Проверяет, что при возникновении необработанного исключения middleware
    /// возвращает код ответа: 500, тип и сообщение исключения.
    /// </summary>
    [Fact]
    public async Task Invoke_ShouldReturn500AndNeutralErrorType_WhenUnhandledExceptionIsThrown()
    {
        // Arrange
        var context = CreateContext();
        var middleware = CreateMiddleware(_ => throw new InvalidOperationException(ErrorMessages.InternalServerError));

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        var response = await ReadResponse(context, GetOptions());
        Assert.Equal(ProblemDetailsTypes.InternalServerError, response.Type);
        Assert.Equal(ErrorMessages.InternalServerError, response.Title);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Equal(MediaTypeNames.Application.ProblemJson, context.Response.ContentType);
        Assert.Equal(ErrorMessages.InternalServerError, response.Detail);
        Assert.Equal(context.Request.Path, response.Instance);
    }

    /// <summary>
    /// Создаёт экземпляр глобального обработчика необработанных исключений.
    /// </summary>
    private static GlobalExceptionHandlingMiddleware CreateMiddleware(RequestDelegate next)
        => new(next, NullLogger<GlobalExceptionHandlingMiddleware>.Instance);

    /// <summary>
    /// Создаёт HTTP контекст с тестовым запросом и потоком для записи ответа.
    /// </summary>
    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.Request.Method = "GET";
        context.Request.Path = "/test";
        return context;
    }

    /// <summary>
    /// Возвращает настройки сериализации JSON.
    /// </summary>
    private static JsonSerializerOptions GetOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Читает и десериализует JSON-ответ middleware в объект ошибки.
    /// </summary>
    /// <param name="context">HTTP контекст.</param>
    /// <param name="options">Настройки сериализации JSON.</param>
    private static async Task<ProblemDetails> ReadResponse(DefaultHttpContext context, JsonSerializerOptions options)
    {
        context.Response.Body.Position = 0;

        using var reader = new StreamReader(context.Response.Body);
        var json = await reader.ReadToEndAsync();

        return Assert.IsType<ProblemDetails>(JsonSerializer.Deserialize<ProblemDetails>(json, options));
    }
}
