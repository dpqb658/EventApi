using EventApi.Application.Services;
using EventApi.Domain.Constants;
using EventApi.Domain.Exceptions;
using Xunit;

namespace EventApi.Tests;

public class EventServiceTests : IAsyncDisposable
{
    private static readonly DateTime BaseDate = DateTime.UtcNow;
    private readonly ServiceHelper _serviceHelper;
    private readonly IEventService _eventService;

    public EventServiceTests()
    {
        _serviceHelper = ServiceHelper.Create();
        _eventService = _serviceHelper.GetService<IEventService>();
    }

    public async ValueTask DisposeAsync()
    {
        await _serviceHelper.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Проверяет создание мероприятия.
    /// </summary>
    [Fact]
    public async Task Create_ShouldCreateEvent()
    {
        // Arrange
        var title = new string('a', ColumnLengths.TitleMaxLength);
        var description = new string('a', ColumnLengths.DescriptionMaxLength);

        // Act
        var result = await _eventService.CreateAsync(
            title,
            description,
            BaseDate,
            BaseDate.AddHours(2),
            10
        );

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(title, result.Title);
        Assert.Equal(description, result.Description);
        Assert.Equal(BaseDate, result.StartAt);
        Assert.Equal(BaseDate.AddHours(2), result.EndAt);
        Assert.Equal(10, result.TotalSeats);
        Assert.Equal(result.TotalSeats, result.AvailableSeats);
    }

    /// <summary>
    /// Проверяет получение всех мероприятий без фильтров.
    /// </summary>
    [Fact]
    public async Task GetEventList_ShouldReturnAllEvents_WhenNoFiltersAreSpecified()
    {
        // Arrange
        await _eventService.CreateAsync(
            "Заголовок 1",
            null,
            BaseDate,
            BaseDate.AddDays(1),
            10
        );
        await _eventService.CreateAsync(
            "Заголовок 2",
            null,
            BaseDate.AddDays(2),
            BaseDate.AddDays(3),
            10
        );

        // Act
        var result = await _eventService.GetEventListAsync(null, null, null);

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
    }

    /// <summary>
    /// Проверяет получение мероприятия по Id.
    /// </summary>
    [Fact]
    public async Task GetById_ShouldReturnExistingEvent()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );

        // Act
        var result = await _eventService.GetByIdAsync(created.Id);

        // Assert
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Заголовок", result.Title);
    }

    /// <summary>
    /// Проверяет, что есть ошибка, если мероприятие не найдено по Id.
    /// </summary>
    [Fact]
    public async Task GetById_ShouldThrowNotFoundException_WhenEventDoesNotExist()
    {
        // Act
        await Assert.ThrowsAsync<NotFoundException>(() => _eventService.GetByIdAsync(Guid.NewGuid()));
    }

    /// <summary>
    /// Проверяет обновление мероприятия.
    /// </summary>
    [Fact]
    public async Task Update_ShouldUpdateExistingEvent()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок 1",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );

        // Act
        var result = await _eventService.UpdateAsync(
            created.Id,
            "Заголовок 2",
            "Описание 2",
            BaseDate.AddHours(1),
            BaseDate.AddHours(2)
        );

        // Assert
        Assert.Equal(created.Id, result.Id);
        Assert.Equal("Заголовок 2", result.Title);
        Assert.Equal("Описание 2", result.Description);
        Assert.Equal(BaseDate.AddHours(1), result.StartAt);
        Assert.Equal(BaseDate.AddHours(2), result.EndAt);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при обновлении, если мероприятие не найдено по Id.
    /// </summary>
    [Fact]
    public async Task Update_ShouldThrowNotFoundException_WhenEventDoesNotExist()
    {
        // Act
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _eventService.UpdateAsync(
                Guid.NewGuid(),
                "Заголовок",
                null,
                BaseDate,
                BaseDate.AddHours(1)
            )
        );
    }

    /// <summary>
    /// Проверяет, что есть ошибка при создании мероприятия с пустым заголовком.
    /// </summary>
    /// <param name="title">Заголовок.</param>
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task Create_ShouldThrowValidationException_WhenTitleIsEmpty(string? title)
    {
        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.CreateAsync(
                title!,
                null,
                BaseDate,
                BaseDate.AddHours(2),
                10
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.TitleRequired, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при создании мероприятия, если длина заголовка больше максимальной.
    /// </summary>
    [Fact]
    public async Task Create_ShouldThrowValidationException_WhenTitleIsTooLong()
    {
        // Arrange
        var title = new string('a', ColumnLengths.TitleMaxLength + 1);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.CreateAsync(
                title,
                null,
                BaseDate,
                BaseDate.AddHours(2),
                10
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.TitleTooLong, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при создании мероприятия, если длина описания больше максимальной.
    /// </summary>
    [Fact]
    public async Task Create_ShouldThrowValidationException_WhenDescriptionIsTooLong()
    {
        // Arrange
        var description = new string('a', ColumnLengths.DescriptionMaxLength + 1);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.CreateAsync(
                "Заголовок",
                description,
                BaseDate,
                BaseDate.AddHours(2),
                10
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.DescriptionTooLong, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при создании мероприятия с некорректными датами.
    /// </summary>
    [Fact]
    public async Task Create_ShouldThrowValidationException_WhenDatesAreInvalid()
    {
        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.CreateAsync(
                "Заголовок",
                null,
                BaseDate.AddHours(2),
                BaseDate,
                10
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.EndAtMustBeAfterStartAt, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации, если общее количество мест меньше 1.
    /// </summary>
    /// <param name="totalSeats">Общее количество мест.</param>
    [Theory]
    [InlineData(EventRules.TotalSeatsMin - 1)]
    [InlineData(-1)]
    public async Task Create_ShouldThrowValidationException_WhenTotalSeatsAreInvalid(int totalSeats)
    {
        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.CreateAsync(
                "Заголовок",
                null,
                BaseDate,
                BaseDate.AddHours(2),
                totalSeats
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.TotalSeatsMin, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при обновлении мероприятия с пустым заголовком.
    /// </summary>
    /// <param name="title">Заголовок.</param>
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public async Task Update_ShouldThrowValidationException_WhenTitleIsEmpty(string? title)
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.UpdateAsync(
                created.Id,
                title!,
                null,
                BaseDate,
                BaseDate.AddHours(1)
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.TitleRequired, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при обновлении мероприятия, если длина заголовка больше максимальной.
    /// </summary>
    [Fact]
    public async Task Update_ShouldThrowValidationException_WhenTitleIsTooLong()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );
        var title = new string('a', ColumnLengths.TitleMaxLength + 1);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.UpdateAsync(
                created.Id,
                title,
                null,
                BaseDate,
                BaseDate.AddHours(1)
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.TitleTooLong, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при обновлении мероприятия, если длина описания больше максимальной.
    /// </summary>
    [Fact]
    public async Task Update_ShouldThrowValidationException_WhenDescriptionIsTooLong()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );
        var description = new string('a', ColumnLengths.DescriptionMaxLength + 1);

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.UpdateAsync(
                created.Id,
                "Заголовок",
                description,
                BaseDate,
                BaseDate.AddHours(1)
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.DescriptionTooLong, exception.Message);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при обновлении мероприятия с некорректными датами.
    /// </summary>
    [Fact]
    public async Task Update_ShouldThrowValidationException_WhenDatesAreInvalid()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );

        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.UpdateAsync(
                created.Id,
                "Заголовок",
                null,
                BaseDate.AddHours(2),
                BaseDate
            )
        );

        // Assert
        Assert.Equal(ValidationMessages.EndAtMustBeAfterStartAt, exception.Message);
    }

    /// <summary>
    /// Проверяет, что мероприятие не изменилось, если обновление не прошло валидацию.
    /// </summary>
    [Fact]
    public async Task Update_ShouldLeaveEventUnchanged_WhenEventIsInvalid()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            "Описание",
            BaseDate,
            BaseDate.AddHours(1),
            10
        );

        // Act
        await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.UpdateAsync(
                created.Id,
                string.Empty,
                "Новое описание",
                BaseDate.AddDays(1),
                BaseDate.AddDays(2)
            )
        );

        // Assert
        var stored = await _eventService.GetByIdAsync(created.Id);
        Assert.Equal(created.Title, stored.Title);
        Assert.Equal(created.Description, stored.Description);
        Assert.Equal(created.StartAt, stored.StartAt);
        Assert.Equal(created.EndAt, stored.EndAt);
        Assert.Equal(created.TotalSeats, stored.TotalSeats);
        Assert.Equal(created.AvailableSeats, stored.AvailableSeats);
    }

    /// <summary>
    /// Проверяет удаление существующего мероприятия.
    /// </summary>
    [Fact]
    public async Task Delete_ShouldRemoveExistingEvent()
    {
        // Arrange
        var created = await _eventService.CreateAsync(
            "Заголовок",
            null,
            BaseDate,
            BaseDate.AddHours(1),
            10
        );

        // Act
        await _eventService.DeleteAsync(created.Id);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _eventService.GetByIdAsync(created.Id));
        Assert.Empty((await _eventService.GetEventListAsync(null, null, null)).Items);
    }

    /// <summary>
    /// Проверяет, что есть ошибка при удалении, если мероприятие не найдено по Id.
    /// </summary>
    [Fact]
    public async Task Delete_ShouldThrowNotFoundException_WhenEventDoesNotExist()
    {
        // Act
        await Assert.ThrowsAsync<NotFoundException>(() => _eventService.DeleteAsync(Guid.NewGuid()));
    }

    /// <summary>
    /// Проверяет, что есть ошибка валидации при некорректных параметрах пагинации.
    /// </summary>
    /// <param name="page">Номер страницы.</param>
    /// <param name="pageSize">Количество элементов на странице.</param>
    /// <param name="expectedMessage">Сообщение об ошибке.</param>
    [Theory]
    [InlineData(PaginationRules.PageMax, PaginationRules.PageSizeMax, ValidationMessages.PageMax)]
    [InlineData(PaginationRules.PageMin - 1, 10, ValidationMessages.PageMin)]
    [InlineData(-1, 10, ValidationMessages.PageMin)]
    [InlineData(1, PaginationRules.PageSizeMin - 1, ValidationMessages.PageSizeRange)]
    [InlineData(1, -1, ValidationMessages.PageSizeRange)]
    public async Task GetEventList_ShouldThrowValidationException_WhenPaginationIsInvalid(int page, int pageSize, string expectedMessage)
    {
        // Act
        var exception = await Assert.ThrowsAsync<ValidationException>(() =>
            _eventService.GetEventListAsync(
                null,
                null,
                null,
                page,
                pageSize
            )
        );

        // Assert
        Assert.Equal(expectedMessage, exception.Message);
    }

    /// <summary>
    /// Проверяет фильтрацию по дате начала.
    /// </summary>
    [Fact]
    public async Task GetEventList_ShouldFilterByFromDate()
    {
        // Arrange
        await _eventService.CreateAsync(
            "Тестовый заголовок 1",
            null,
            BaseDate,
            BaseDate.AddDays(1),
            10
        );
        await _eventService.CreateAsync(
            "Тестовый заголовок 2",
            null,
            BaseDate.AddDays(1),
            BaseDate.AddDays(2),
            10
        );
        await _eventService.CreateAsync(
            "Заголовок 3",
            null,
            BaseDate.AddDays(2),
            BaseDate.AddDays(3),
            10
        );

        // Act
        var result = await _eventService.GetEventListAsync(
            null,
            BaseDate.AddDays(1),
            null
        );

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(["Тестовый заголовок 2", "Заголовок 3"], result.Items.Select(e => e.Title));
    }

    /// <summary>
    /// Проверяет фильтрацию по дате завершения.
    /// </summary>
    [Fact]
    public async Task GetEventList_ShouldFilterByToDate()
    {
        // Arrange
        await _eventService.CreateAsync(
            "Тестовый заголовок 1",
            null,
            BaseDate,
            BaseDate.AddDays(1),
            10
        );
        await _eventService.CreateAsync(
            "Тестовый заголовок 2",
            null,
            BaseDate.AddDays(1),
            BaseDate.AddDays(2),
            10
        );
        await _eventService.CreateAsync(
            "Заголовок 3",
            null,
            BaseDate.AddDays(2),
            BaseDate.AddDays(3),
            10
        );

        // Act
        var result = await _eventService.GetEventListAsync(
            null,
            null,
            BaseDate.AddDays(2)
        );

        // Assert
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(["Тестовый заголовок 1", "Тестовый заголовок 2"], result.Items.Select(e => e.Title));
    }

    /// <summary>
    /// Проверяет пагинацию результатов.
    /// </summary>
    [Fact]
    public async Task GetEventList_ShouldPaginate()
    {
        // Arrange
        for (var i = 1; i <= 25; i++)
        {
            await _eventService.CreateAsync(
                $"Заголовок {i}",
                null,
                BaseDate.AddDays(i),
                BaseDate.AddDays(i).AddHours(1),
                10
            );
        }

        // Act
        var result = await _eventService.GetEventListAsync(
            null,
            null,
            null,
            page: 2,
            pageSize: 10
        );

        // Assert
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(10, result.Items.Count);
        Assert.Equal("Заголовок 11", result.Items.First().Title);
    }
}
