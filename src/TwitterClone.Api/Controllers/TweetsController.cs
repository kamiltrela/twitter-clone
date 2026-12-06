using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Infrastructure;
using TwitterClone.Application.Tweets;

namespace TwitterClone.Api.Controllers;

[Route("api/tweets")]
[Authorize]
public sealed class TweetsController(ITweetService tweets, ILikeService likes, ICurrentUser me) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post(PostTweetRequest request, CancellationToken ct) =>
        FromResult(await tweets.PostAsync(me.RequiredId, request, ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        FromResult(await tweets.GetAsync(id, me.Id, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        FromResult(await tweets.DeleteAsync(id, me.RequiredId, ct));

    [HttpPost("{id:guid}/like")]
    public async Task<IActionResult> Like(Guid id, CancellationToken ct) =>
        FromResult(await likes.LikeAsync(id, me.RequiredId, ct));

    [HttpDelete("{id:guid}/like")]
    public async Task<IActionResult> Unlike(Guid id, CancellationToken ct) =>
        FromResult(await likes.UnlikeAsync(id, me.RequiredId, ct));
}
