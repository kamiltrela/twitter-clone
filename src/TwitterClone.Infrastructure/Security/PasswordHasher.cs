using Microsoft.AspNetCore.Identity;
using TwitterClone.Domain.Users;
using IAppPasswordHasher = TwitterClone.Application.Abstractions.Security.IPasswordHasher;

namespace TwitterClone.Infrastructure.Security;

/// <summary>Adapter over ASP.NET Core Identity's PBKDF2 password hasher.</summary>
internal sealed class PasswordHasher : IAppPasswordHasher
{
    private readonly PasswordHasher<User> _inner = new();

    public string Hash(User user, string password) => _inner.HashPassword(user, password);

    public bool Verify(User user, string password) =>
        _inner.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
