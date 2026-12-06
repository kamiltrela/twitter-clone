using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Infrastructure;
using TwitterClone.Application.Timeline;

namespace TwitterClone.Api.Controllers;

[Route("api/timeline")]
[Authorize]
public sealed class TimelineController(ITimelineService timeline, ICurrentUser me) : ApiControllerBase
{
    [HttpGet("home")]
    public async Task<IActionResult> Home([FromQuery] string? cursor, [FromQuery] int? pageSize, CancellationToken ct) =>
        FromResult(await timeline.GetHomeAsync(me.RequiredId, cursor, pageSize, ct));
}
