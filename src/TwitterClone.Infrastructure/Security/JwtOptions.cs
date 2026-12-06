namespace TwitterClone.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "TwitterClone";
    public string Audience { get; set; } = "TwitterClone";

    /// <summary>HMAC-SHA256 signing key; at least 32 bytes. Keep real values out of source control.</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int LifetimeMinutes { get; set; } = 60 * 24;
}
