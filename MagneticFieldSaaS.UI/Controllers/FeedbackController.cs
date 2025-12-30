using Microsoft.AspNetCore.Mvc;
using MagneticFieldSaaS.UI.Services.Feedback;
using MagneticFieldSaaS.UI.Controllers.Feedback;

namespace MagneticFieldSaaS.UI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FeedbackController : ControllerBase
{
    private readonly IFeedbackWriter _writer;
    private readonly ILogger<FeedbackController> _logger;

    public FeedbackController(IFeedbackWriter writer, ILogger<FeedbackController> logger)
    {
        _writer = writer;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FeedbackRequestDto dto, CancellationToken ct)
    {
        var entry = new FeedbackEntry
        {
            PageKey = string.IsNullOrWhiteSpace(dto.PageKey) ? "API" : dto.PageKey.Trim(),
            Email = dto.Email,
            Message = dto.Message ?? string.Empty,
            Type = dto.Type,
            Rating = dto.Rating,

            IncludeSnapshot = dto.IncludeSnapshot,
            Snapshot = dto.IncludeSnapshot ? dto.Snapshot : null,
            SnapshotLabel = "Snapshot",

            PagePath = HttpContext.Request.Path.Value,
            UserAgent = Request.Headers.UserAgent.ToString(),
            RemoteIp = HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        var result = await HttpContext.HandleFeedbackAsync(_writer, entry, _logger, ct);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage });

        return Ok(new { message = "Feedback received." });
    }
}
