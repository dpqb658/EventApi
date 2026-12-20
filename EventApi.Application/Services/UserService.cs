using EventApi.Application.Abstractions;
using EventApi.Domain.Constants;
using EventApi.Domain.Entities;
using EventApi.Domain.Exceptions;

namespace EventApi.Application.Services;

/// <summary>
/// Сервис для регистрации и авторизации пользователя.
/// </summary>
public class UserService(ITokenService tokenService, IPasswordHasher passwordHasher, IUserRepository userRepository) : IUserService
{
    private readonly ITokenService _tokenService = tokenService;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;
    private readonly IUserRepository _userRepository = userRepository;

    /// <inheritdoc/>
    public async Task RegisterAsync(string login, string password, UserRole role, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationException(ValidationMessages.PasswordRequired);
        }

        if (password.Length < ColumnLengths.PasswordMinLength || password.Length > ColumnLengths.PasswordMaxLength)
        {
            throw new ValidationException(ValidationMessages.PasswordLengthRange);
        }

        if (await _userRepository.GetByLoginAsync(login, ct) is not null)
        {
            throw new ValidationException(ValidationMessages.LoginAlreadyTaken);
        }

        var user = User.Create(
            login,
            _passwordHasher.Hash(password),
            role
        );
        await _userRepository.AddAsync(user, ct);
        await _userRepository.SaveChangesAsync(ct);
    }

    /// <inheritdoc/>
    public async Task<string> LoginAsync(string login, string password, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        var user = await _userRepository.GetByLoginAsync(login, ct);

        if (user is null || !_passwordHasher.Verify(password, user.PasswordHash))
        {
            throw new ValidationException(ValidationMessages.InvalidCredentials);
        }

        return _tokenService.GenerateToken(user);
    }
}
