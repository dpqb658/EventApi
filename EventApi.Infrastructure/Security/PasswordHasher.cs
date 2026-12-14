using EventApi.Application.Abstractions;
using System.Security.Cryptography;
using System.Text;

namespace EventApi.Infrastructure.Security;

/// <summary>
/// Сервис для хеширования пароля.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    /// <inheritdoc/>
    public string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    /// <inheritdoc/>
    public bool Verify(string password, string hash)
    {
        return hash == Hash(password);
    }
}
