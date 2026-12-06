using System.IdentityModel.Tokens.Jwt;

namespace TwitterClone.Api.Infrastructure;

/// <summary>The authenticated caller, read from the JWT "sub" claim.</summary>
public interface ICurrentUser
{
    Guid? Id { get; }
    Guid RequiredId { get; }
}

internal sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? Id =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;

    public Guid RequiredId => Id ?? throw new UnauthorizedAccessException("No authenticated user.");
}
