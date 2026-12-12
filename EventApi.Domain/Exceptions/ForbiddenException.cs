namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда у пользователя нет прав на операцию.
/// </summary>
/// <param name="message">Сообщение об ошибке.</param>
/// <param name="id">Уникальный идентификатор.</param>
public class ForbiddenException(string message, Guid id) : Exception(string.Format(message, id))
{
}
