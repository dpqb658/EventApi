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
    /// <param name="title">Пустое значение заголовка.</param>
    [Theory]
    [InlineData(true, null)]
    [InlineData(true, "")]
    [InlineData(true, "  ")]
    [InlineData(false, null)]
    [InlineData(false, "")]
    [InlineData(false, "  ")]
    public void Validate_ShouldReturnError_WhenTitleIsEmpty(bool isCreate, string? title)
    {
        // Arrange
        EventRequestBase dto = isCreate
            ? new CreateEventRequest()
            : new UpdateEventRequest();

        dto.Title = title;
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
    [InlineData(EventRules.TotalSeatsMin - 1, ValidationMessages.TotalSeatsMin)]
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
        var dto = new EventFilterParameters { Page = PaginationRules.PageMin - 1 };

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
    /// Проверяет, что есть ошибка валидации, если количество элементов на странице вне допустимых пределов.
    /// </summary>
    /// <param name="pageSize">Количество элементов на странице.</param>
    [Theory]
    [InlineData(PaginationRules.PageSizeMin - 1)]
    [InlineData(PaginationRules.PageSizeMax + 1)]
    public void Validate_ShouldReturnError_WhenPageSizeIsOutOfRange(int pageSize)
    {
        // Arrange
        var dto = new EventFilterParameters { PageSize = pageSize };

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
    /// Проверяет, что есть ошибка валидации при пустом логине.
    /// </summary>
    /// <param name="isRegister">Признак регистрации или авторизации.</param>
    /// <param name="login">Пустое значение логина.</param>
    [Theory]
    [InlineData(true, null)]
    [InlineData(true, "")]
    [InlineData(true, "  ")]
    [InlineData(false, null)]
    [InlineData(false, "")]
    [InlineData(false, "  ")]
    public void Validate_ShouldReturnError_WhenLoginIsEmpty(bool isRegister, string? login)
    {
        // Arrange
        AuthRequestBase dto = isRegister
            ? new RegisterRequest()
            : new LoginRequest();

        dto.Login = login;
        dto.Password = "Пароль12";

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

        Assert.Equal(ValidationMessages.LoginRequired, result.ErrorMessage);
        Assert.Contains(nameof(AuthRequestBase.Login), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации при пустом пароле.
    /// </summary>
    /// <param name="isRegister">Признак регистрации или авторизации.</param>
    /// <param name="password">Пустое значение пароля.</param>
    [Theory]
    [InlineData(true, null)]
    [InlineData(true, "")]
    [InlineData(true, "  ")]
    [InlineData(false, null)]
    [InlineData(false, "")]
    [InlineData(false, "  ")]
    public void Validate_ShouldReturnError_WhenPasswordIsEmpty(bool isRegister, string? password)
    {
        // Arrange
        AuthRequestBase dto = isRegister
            ? new RegisterRequest()
            : new LoginRequest();

        dto.Login = "Логин";
        dto.Password = password;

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

        Assert.Equal(ValidationMessages.PasswordRequired, result.ErrorMessage);
        Assert.Contains(nameof(AuthRequestBase.Password), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если длина логина вне допустимого диапазона.
    /// </summary>
    /// <param name="isRegister">Признак регистрации или авторизации.</param>
    /// <param name="length">Длина логина.</param>
    [Theory]
    [InlineData(true, ColumnLengths.LoginMinLength - 1)]
    [InlineData(true, ColumnLengths.LoginMaxLength + 1)]
    [InlineData(false, ColumnLengths.LoginMinLength - 1)]
    [InlineData(false, ColumnLengths.LoginMaxLength + 1)]
    public void Validate_ShouldReturnError_WhenLoginLengthIsOutOfRange(bool isRegister, int length)
    {
        // Arrange
        AuthRequestBase dto = isRegister
            ? new RegisterRequest()
            : new LoginRequest();

        dto.Login = new string('a', length);
        dto.Password = "Пароль12";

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

        Assert.Equal(ValidationMessages.LoginLengthRange, result.ErrorMessage);
        Assert.Contains(nameof(AuthRequestBase.Login), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что нет ошибки валидации, если длина логина
    /// равна нижней или верхней границе диапазона.
    /// </summary>
    /// <param name="isRegister">Признак регистрации или авторизации.</param>
    /// <param name="length">Длина логина.</param>
    [Theory]
    [InlineData(true, ColumnLengths.LoginMinLength)]
    [InlineData(true, ColumnLengths.LoginMaxLength)]
    [InlineData(false, ColumnLengths.LoginMinLength)]
    [InlineData(false, ColumnLengths.LoginMaxLength)]
    public void Validate_ShouldNotReturnError_WhenLoginLengthIsWithinRange(bool isRegister, int length)
    {
        // Arrange
        AuthRequestBase dto = isRegister
            ? new RegisterRequest()
            : new LoginRequest();

        dto.Login = new string('a', length);
        dto.Password = "Пароль12";

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        Assert.Empty(results);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если длина пароля вне допустимого диапазона.
    /// </summary>
    /// <param name="isRegister">Признак регистрации или авторизации.</param>
    /// <param name="length">Длина пароля.</param>
    [Theory]
    [InlineData(true, ColumnLengths.PasswordMinLength - 1)]
    [InlineData(true, ColumnLengths.PasswordMaxLength + 1)]
    [InlineData(false, ColumnLengths.PasswordMinLength - 1)]
    [InlineData(false, ColumnLengths.PasswordMaxLength + 1)]
    public void Validate_ShouldReturnError_WhenPasswordLengthIsOutOfRange(bool isRegister, int length)
    {
        // Arrange
        AuthRequestBase dto = isRegister
            ? new RegisterRequest()
            : new LoginRequest();

        dto.Login = "Логин";
        dto.Password = new string('a', length);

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

        Assert.Equal(ValidationMessages.PasswordLengthRange, result.ErrorMessage);
        Assert.Contains(nameof(AuthRequestBase.Password), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что нет ошибки валидации, если длина пароля
    /// равна нижней или верхней границе диапазона.
    /// </summary>
    /// <param name="isRegister">Признак регистрации или авторизации.</param>
    /// <param name="length">Длина пароля.</param>
    [Theory]
    [InlineData(true, ColumnLengths.PasswordMinLength)]
    [InlineData(true, ColumnLengths.PasswordMaxLength)]
    [InlineData(false, ColumnLengths.PasswordMinLength)]
    [InlineData(false, ColumnLengths.PasswordMaxLength)]
    public void Validate_ShouldNotReturnError_WhenPasswordLengthIsWithinRange(bool isRegister, int length)
    {
        // Arrange
        AuthRequestBase dto = isRegister
            ? new RegisterRequest()
            : new LoginRequest();

        dto.Login = "Логин";
        dto.Password = new string('a', length);

        var results = new List<ValidationResult>();

        // Act
        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            validateAllProperties: true
        );

        // Assert
        Assert.Empty(results);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если такая роль не существует.
    /// </summary>
    /// <param name="role">Значение роли.</param>
    [Theory]
    [InlineData("Supervisor")]
    [InlineData("admin")]
    [InlineData("100")]
    public void Validate_ShouldReturnError_WhenRoleIsUnknown(string role)
    {
        // Arrange
        var dto = new RegisterRequest
        {
            Login = "Логин",
            Password = "Пароль12",
            Role = role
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

        Assert.Equal(ValidationMessages.RoleInvalid, result.ErrorMessage);
        Assert.Contains(nameof(RegisterRequest.Role), result.MemberNames);
    }

    /// <summary>
    /// Проверяет, что нет ошибки валидации, когда роль не указана или существует.
    /// </summary>
    /// <param name="role">Значение роли.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("User")]
    [InlineData("Admin")]
    public void Validate_ShouldNotReturnError_WhenRoleIsMissingOrValid(string? role)
    {
        // Arrange
        var dto = new RegisterRequest
        {
            Login = "Логин",
            Password = "Пароль12",
            Role = role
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
        Assert.Empty(results);
    }
}
