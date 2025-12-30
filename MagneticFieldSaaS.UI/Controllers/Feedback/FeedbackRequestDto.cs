using MagneticFieldSaaS.UI.Services.Feedback;

namespace MagneticFieldSaaS.UI.Controllers.Feedback;

public sealed class FeedbackRequestDto
{
    public string? PageKey { get; set; }
    public string? Email { get; set; }
    public string? Message { get; set; }

    public FeedbackType Type { get; set; } = FeedbackType.Feature;
    public int? Rating { get; set; }

    // optional snapshot object (raw JSON)
    public object? Snapshot { get; set; }
    public bool IncludeSnapshot { get; set; } = false;
}
