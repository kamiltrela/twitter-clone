using TwitterClone.Application.Users;

namespace TwitterClone.Application.Auth;

public sealed record RegisterRequest(string Username, string Email, string DisplayName, string Password);
public sealed record LoginRequest(string UsernameOrEmail, string Password);
public sealed record AuthResponse(string Token, DateTime ExpiresAt, UserSummaryDto User);
