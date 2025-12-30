namespace MagneticFieldSaaS.UI.Services.Feedback;

public sealed class FeedbackEntry
{
    public required string PageKey { get; init; }          // "Helix", "DoubleCylinder", ...
    public string? Email { get; init; }
    public required string Message { get; init; }

    public FeedbackType Type { get; init; } = FeedbackType.Feature;

    /// <summary>
    /// 1..5, null = not provided
    /// </summary>
    public int? Rating { get; init; }

    public bool IncludeSnapshot { get; init; }
    public object? Snapshot { get; init; }                 // обычно Model.Input
    public string SnapshotLabel { get; init; } = "Input";  // "InputSnapshot", "Input", etc.

    // полезно для расследований (можно убрать)
    public string? PagePath { get; init; }                 // Request.Path
    public string? UserAgent { get; init; }                // Request.Headers["User-Agent"]
    public string? RemoteIp { get; init; }                 // HttpContext.Connection.RemoteIpAddress
}

