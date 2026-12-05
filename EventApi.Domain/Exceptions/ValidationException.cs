namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда нарушены правила валидации.
/// </summary>
/// <param name="message">Сообщение об ошибке.</param>
public class ValidationException(string message) : Exception(message)
{
}
