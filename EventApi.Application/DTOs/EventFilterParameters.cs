using EventApi.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace EventApi.Application.DTOs;

/// <summary>
/// Параметры для фильтрации и пагинации мероприятий.
/// </summary>
public class EventFilterParameters
{
    /// <summary>
    /// Поиск по заголовку.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Мероприятия, которые начинаются не раньше указанной даты.
    /// </summary>
    public DateTime? From { get; set; }

    /// <summary>
    /// Мероприятия, которые заканчиваются не позже указанной даты.
    /// </summary>
    public DateTime? To { get; set; }

    /// <summary>
    /// Номер страницы. По умолчанию 1.
    /// </summary>
    [Range(PaginationRules.PageMin, PaginationRules.PageMax, ErrorMessage = ValidationMessages.PageMin)]
    public int Page { get; set; } = PaginationRules.PageDefault;

    /// <summary>
    /// Количество элементов на странице.
    /// </summary>
    [Range(PaginationRules.PageSizeMin, PaginationRules.PageSizeMax, ErrorMessage = ValidationMessages.PageSizeRange)]
    public int PageSize { get; set; } = PaginationRules.PageSizeDefault;
}
