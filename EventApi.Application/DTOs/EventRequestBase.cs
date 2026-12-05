using EventApi.Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace EventApi.Application.DTOs;

/// <summary>
/// Общая модель запроса для создания и обновления мероприятия.
/// </summary>
public abstract class EventRequestBase : IValidatableObject
{
    /// <summary>
    /// Заголовок.
    /// </summary>    
    [Required(ErrorMessage = ValidationMessages.TitleRequired)]
    [StringLength(ColumnLengths.TitleMaxLength, ErrorMessage = ValidationMessages.TitleTooLong)]
    public string? Title { get; set; }

    /// <summary>
    /// Описание.
    /// </summary>  
    [StringLength(ColumnLengths.DescriptionMaxLength, ErrorMessage = ValidationMessages.DescriptionTooLong)]
    public string? Description { get; set; }

    /// <summary>
    /// Дата и время начала.
    /// </summary>    
    [Required(ErrorMessage = ValidationMessages.StartAtRequired)]
    public DateTime? StartAt { get; set; }

    /// <summary>
    /// Дата и время завершения.
    /// </summary>    
    [Required(ErrorMessage = ValidationMessages.EndAtRequired)]
    public DateTime? EndAt { get; set; }

    /// <summary>
    /// Валидация даты завершения.
    /// </summary>
    /// <param name="validationContext"></param>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartAt.HasValue && EndAt.HasValue && EndAt.Value <= StartAt.Value)
        {
            yield return new ValidationResult(
                ValidationMessages.EndAtMustBeAfterStartAt, [nameof(EndAt)]
            );
        }
    }
}
