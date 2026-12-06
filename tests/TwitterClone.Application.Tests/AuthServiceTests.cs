using TwitterClone.Application.Auth;
using TwitterClone.Application.Common;

namespace TwitterClone.Application.Tests;

public class AuthServiceTests
{
    [Fact]
    public async Task Register_creates_user_and_returns_token()
    {
        var app = new TestApp();
        var result = await app.Auth.RegisterAsync(new("alice", "Alice@Example.com", "Alice", "password123"));

        Assert.True(result.IsSuccess);
        Assert.Equal("token-alice", result.Value.Token);
        var user = Assert.Single(app.Store.Users);
        Assert.Equal("alice@example.com", user.Email);
        Assert.Equal("hashed:password123", user.PasswordHash);
    }

    [Fact]
    public async Task Register_rejects_taken_username_case_insensitively()
    {
        var app = new TestApp();
        await app.RegisterAsync("alice");

        var result = await app.Auth.RegisterAsync(new("ALICE", "other@example.com", "A", "password123"));

        Assert.Equal(ErrorType.Conflict, result.Error?.Type);
    }

    [Theory]
    [InlineData("ab", "a@b.c", "password123")]          // username too short
    [InlineData("bad name", "a@b.c", "password123")]    // invalid characters
    [InlineData("alice", "not-an-email", "password123")]
    [InlineData("alice", "a@b.c", "short")]
    public async Task Register_validates_input(string username, string email, string password)
    {
        var result = await new TestApp().Auth.RegisterAsync(new(username, email, "Name", password));
        Assert.Equal(ErrorType.Validation, result.Error?.Type);
    }

    [Theory]
    [InlineData("alice")]
    [InlineData("alice@example.com")]
    public async Task Login_accepts_username_or_email(string key)
    {
        var app = new TestApp();
        await app.RegisterAsync("alice");

        var result = await app.Auth.LoginAsync(new LoginRequest(key, "password123"));

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Login_rejects_wrong_password()
    {
        var app = new TestApp();
        await app.RegisterAsync("alice");

        var result = await app.Auth.LoginAsync(new LoginRequest("alice", "wrong-password"));

        Assert.Equal(ErrorType.Unauthorized, result.Error?.Type);
    }
}
