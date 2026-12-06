using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Infrastructure;
using TwitterClone.Application.Tweets;
using TwitterClone.Application.Users;

namespace TwitterClone.Api.Controllers;

[Route("api/users/{username}")]
[Authorize]
public sealed class UsersController(
    IUserService users,
    IFollowService follows,
    ITweetService tweets,
    ICurrentUser me) : ApiControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Profile(string username, CancellationToken ct) =>
        FromResult(await users.GetProfileAsync(username, me.Id, ct));

    [HttpGet("tweets")]
    [AllowAnonymous]
    public async Task<IActionResult> Tweets(string username, [FromQuery] string? cursor, [FromQuery] int? pageSize, CancellationToken ct) =>
        FromResult(await tweets.GetByUserAsync(username, me.Id, cursor, pageSize, ct));

    [HttpPost("follow")]
    public async Task<IActionResult> Follow(string username, CancellationToken ct) =>
        FromResult(await follows.FollowAsync(me.RequiredId, username, ct));

    [HttpDelete("follow")]
    public async Task<IActionResult> Unfollow(string username, CancellationToken ct) =>
        FromResult(await follows.UnfollowAsync(me.RequiredId, username, ct));
}
