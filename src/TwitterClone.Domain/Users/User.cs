using System.Text.RegularExpressions;
using TwitterClone.Domain.Common;

namespace TwitterClone.Domain.Users;

/// <summary>An account. Stored in the relational (SQLite) store.</summary>
public sealed partial class User
{
    public const int UsernameMinLength = 3;
    public const int UsernameMaxLength = 15;
    public const int DisplayNameMaxLength = 50;
    public const int BioMaxLength = 160;
    public const int EmailMaxLength = 254;

    public Guid Id { get; private set; }
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public string Bio { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    private User() { } // EF Core

    public static User Create(string username, string email, string displayName, DateTime createdAtUtc)
    {
        var name = Guard.NotBlank(username, "Username", UsernameMaxLength);
        if (name.Length < UsernameMinLength || !UsernamePattern().IsMatch(name))
            throw new DomainException(
                $"Username must be {UsernameMinLength}-{UsernameMaxLength} letters, digits or underscores.");

        var mail = Guard.NotBlank(email, "Email", EmailMaxLength);
        if (!mail.Contains('@'))
            throw new DomainException("Email is not valid.");

        return new User
        {
            Id = Guid.NewGuid(),
            Username = name,
            Email = mail.ToLowerInvariant(),
            DisplayName = Guard.NotBlank(displayName, "Display name", DisplayNameMaxLength),
            CreatedAt = createdAtUtc,
        };
    }

    public void SetPasswordHash(string hash) =>
        PasswordHash = string.IsNullOrEmpty(hash) ? throw new DomainException("Password hash is required.") : hash;

    public void UpdateProfile(string displayName, string? bio)
    {
        DisplayName = Guard.NotBlank(displayName, "Display name", DisplayNameMaxLength);
        var b = bio?.Trim() ?? string.Empty;
        if (b.Length > BioMaxLength)
            throw new DomainException($"Bio must be at most {BioMaxLength} characters.");
        Bio = b;
    }

    [GeneratedRegex("^[A-Za-z0-9_]+$")]
    private static partial Regex UsernamePattern();
}
