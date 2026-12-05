namespace EventApi.Domain.Exceptions;

/// <summary>
/// Исключение, когда запрошенная запись не найдена.
/// </summary>
/// <param name="message">Сообщение об ошибке.</param>
/// <param name="id">Уникальный идентификатор.</param>
public class NotFoundException(string message, Guid id) : Exception(string.Format(message, id))
{
}
