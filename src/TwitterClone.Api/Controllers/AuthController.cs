using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Infrastructure;
using TwitterClone.Application.Auth;
using TwitterClone.Application.Users;

namespace TwitterClone.Api.Controllers;

[Route("api/auth")]
public sealed class AuthController(IAuthService auth) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct) =>
        FromResult(await auth.RegisterAsync(request, ct));

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct) =>
        FromResult(await auth.LoginAsync(request, ct));
}

[Route("api/me")]
[Authorize]
public sealed class MeController(IUserService users, ICurrentUser me) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct) =>
        FromResult(await users.GetProfileAsync(User.Identity!.Name!, me.Id, ct));

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileRequest request, CancellationToken ct) =>
        FromResult(await users.UpdateProfileAsync(me.RequiredId, request, ct));
}
