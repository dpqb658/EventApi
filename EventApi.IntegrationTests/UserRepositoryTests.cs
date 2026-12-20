using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Infrastructure.DataAccess.Repositories;
using Xunit;

namespace EventApi.IntegrationTests;

[Collection("Database")]
public class UserRepositoryTests(DatabaseHelper helper)
{
    private readonly ServiceHelper _serviceHelper = new(helper);

    /// <summary>
    /// Проверяет сохранение пользователя через репозиторий.
    /// </summary>
    /// <param name="length">Длина логина.</param>
    [Theory]
    [InlineData(ColumnLengths.LoginMinLength)]
    [InlineData(ColumnLengths.LoginMaxLength)]
    public async Task AddAsync_ShouldPersistUser(int length)
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var login = new string('a', length);

        // Act
        var created = await _serviceHelper.CreateUserAsync(login, UserRole.Admin);

        // Assert
        await using var verifyContext = helper.CreateContext();
        var loaded = await new UserRepository(verifyContext).GetByLoginAsync(login);

        Assert.NotNull(loaded);
        Assert.Equal(created.Id, loaded.Id);
        Assert.Equal(login, loaded.Login);
        Assert.Equal(created.PasswordHash, loaded.PasswordHash);
        Assert.Equal(new string('a', ColumnLengths.PasswordHashLength), loaded.PasswordHash);
        Assert.Equal(UserRole.Admin, loaded.Role);
    }

    /// <summary>
    /// Проверяет получение пользователя по логину без учёта регистра.
    /// </summary>
    /// <param name="login">Логин.</param>
    [Theory]
    [InlineData("Логин")]
    [InlineData("логин")]
    [InlineData("ЛОГИН")]
    public async Task GetByLoginAsync_ShouldReturnExistingUser(string login)
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var created = await _serviceHelper.CreateUserAsync("Логин");

        // Act
        await using var actContext = helper.CreateContext();
        var loaded = await new UserRepository(actContext).GetByLoginAsync(login);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(created.Id, loaded.Id);
        Assert.Equal("Логин", loaded.Login);
    }

    /// <summary>
    /// Проверяет, что возвращается null, если логин не существует.
    /// </summary>
    [Fact]
    public async Task GetByLoginAsync_ShouldReturnNull_WhenLoginDoesNotExist()
    {
        // Arrange
        await helper.ResetDatabaseAsync();

        // Act
        await using var context = helper.CreateContext();
        var loaded = await new UserRepository(context).GetByLoginAsync("Логин");

        // Assert
        Assert.Null(loaded);
    }

    /// <summary>
    /// Проверяет получение пользователя через метод блокировки строки.
    /// </summary>
    [Fact]
    public async Task LockAsync_ShouldReturnExistingUser()
    {
        // Arrange
        await helper.ResetDatabaseAsync();
        var created = await _serviceHelper.CreateUserAsync("Логин");

        // Act
        await using var actContext = helper.CreateContext();
        var locked = await new UserRepository(actContext).LockAsync(created.Id);

        // Assert
        Assert.NotNull(locked);
        Assert.Equal(created.Id, locked.Id);
        Assert.Equal("Логин", locked.Login);
    }

    /// <summary>
    /// Проверяет, что возвращается null через метод
    /// блокировки строки, если пользователь не существует.
    /// </summary>
    [Fact]
    public async Task LockAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        await helper.ResetDatabaseAsync();

        // Act
        await using var context = helper.CreateContext();
        var locked = await new UserRepository(context).LockAsync(Guid.NewGuid());

        // Assert
        Assert.Null(locked);
    }
}
