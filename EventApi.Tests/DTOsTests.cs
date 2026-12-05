using EventApi.Application.DTOs;
using EventApi.Domain.Constants;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace EventApi.Tests;

public class DTOsTests
{
    private static readonly DateTime BaseDate = DateTime.UtcNow;

    /// <summary>
    /// Проверяет, что есть ошибка валидации при пустом заголовке.
    /// </summary>
    /// <param name="isCreate">Признак создания или обновления записи.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldReturnError_WhenTitleIsEmpty(bool isCreate)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.Title = null;
        dto.StartAt = BaseDate;
        dto.EndAt = BaseDate.AddHours(1);
        if (dto is CreateEventRequest createRequest)
        {
            createRequest.TotalSeats = 10;
        }

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.TitleRequired, result.ErrorMessage);
        Assert.Contains(nameof(EventRequestBase.Title), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если длина заголовка больше максимальной.
    /// </summary>
    /// <param name="isCreate">Признак создания или обновления записи.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldReturnError_WhenTitleIsTooLong(bool isCreate)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.Title = new string('a', ColumnLengths.TitleMaxLength + 1);
        dto.StartAt = BaseDate;
        dto.EndAt = BaseDate.AddHours(1);
        if (dto is CreateEventRequest createRequest)
        {
            createRequest.TotalSeats = 10;
        }

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.TitleTooLong, result.ErrorMessage);
        Assert.Contains(nameof(EventRequestBase.Title), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если длина описания больше максимальной.
    /// </summary>
    /// <param name="isCreate">Признак создания или обновления записи.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldReturnError_WhenDescriptionIsTooLong(bool isCreate)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.Title = "Заголовок";
        dto.Description = new string('a', ColumnLengths.DescriptionMaxLength + 1);
        dto.StartAt = BaseDate;
        dto.EndAt = BaseDate.AddHours(1);
        if (dto is CreateEventRequest createRequest)
        {
            createRequest.TotalSeats = 10;
        }

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.DescriptionTooLong, result.ErrorMessage);
        Assert.Contains(nameof(EventRequestBase.Description), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации при пустой дате начала.
    /// </summary>
    /// <param name="isCreate">Признак создания или обновления записи.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldReturnError_WhenStartAtIsEmpty(bool isCreate)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.Title = "Заголовок";
        dto.EndAt = BaseDate;
        if (dto is CreateEventRequest createRequest)
        {
            createRequest.TotalSeats = 10;
        }

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.StartAtRequired, result.ErrorMessage);
        Assert.Contains(nameof(EventRequestBase.StartAt), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации при пустой дате завершения.
    /// </summary>
    /// <param name="isCreate">Признак создания или обновления записи.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldReturnError_WhenEndAtIsEmpty(bool isCreate)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.Title = "Заголовок";
        dto.StartAt = BaseDate;
        if (dto is CreateEventRequest createRequest)
        {
            createRequest.TotalSeats = 10;
        }

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.EndAtRequired, result.ErrorMessage);
        Assert.Contains(nameof(EventRequestBase.EndAt), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации при создании или обновлении, если дата начала позднее даты завершения.
    /// </summary>
    /// <param name="isCreate">Признак создания или обновления записи.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_ShouldReturnError_WhenEndAtIsBeforeStartAt(bool isCreate)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.StartAt = BaseDate.AddHours(2);
        dto.EndAt = BaseDate;

        // Act
        var result = dto
            .Validate(new ValidationContext(dto))
            .Single();

        // Assert
        Assert.Equal(ValidationMessages.EndAtMustBeAfterStartAt, result.ErrorMessage);
        Assert.Contains(nameof(EventRequestBase.EndAt), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если общее количество мест
    /// не заполнено или меньше 1.
    /// </summary>
    /// <param name="totalSeats">Значение TotalSeats.</param>
    /// <param name="expectedMessage">Ожидаемое сообщение об ошибке.</param>
    [Theory]
    [InlineData(null, ValidationMessages.TotalSeatsRequired)]
    [InlineData(0, ValidationMessages.TotalSeatsMin)]
    [InlineData(-1, ValidationMessages.TotalSeatsMin)]
    public void Validate_ShouldReturnError_WhenTotalSeatsIsInvalid(int? totalSeats, string expectedMessage)
    {
        // Arrange
        CreateEventRequest dto = new()
        {
            Title = "Заголовок",
            StartAt = BaseDate,
            EndAt = BaseDate.AddHours(1),
            TotalSeats = totalSeats
        };

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(expectedMessage, result.ErrorMessage);
        Assert.Contains(nameof(CreateEventRequest.TotalSeats), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если номер страницы меньше 1.
    /// </summary>
    [Fact]
    public void Validate_ShouldReturnError_WhenPageIsTooSmall()
    {
        // Arrange
        var dto = new EventFilterParameters { Page = 0 };

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.PageMin, result.ErrorMessage);
        Assert.Contains(nameof(EventFilterParameters.Page), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если количество элементов на странице меньше 1.
    /// </summary>
    [Fact]
    public void Validate_ShouldReturnError_WhenPageSizeIsTooSmall()
    {
        // Arrange
        var dto = new EventFilterParameters { PageSize = 0 };

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.PageSizeRange, result.ErrorMessage);
        Assert.Contains(nameof(EventFilterParameters.PageSize), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если количество элементов на странице больше 100.
    /// </summary>
    [Fact]
    public void Validate_ShouldReturnError_WhenPageSizeIsTooLarge()
    {
        // Arrange
        var dto = new EventFilterParameters { PageSize = 101 };

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        var result = results.Single();

        Assert.Equal(ValidationMessages.PageSizeRange, result.ErrorMessage);
        Assert.Contains(nameof(EventFilterParameters.PageSize), result.MemberNames);
    }
}
