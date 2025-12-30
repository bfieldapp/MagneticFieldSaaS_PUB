using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MagneticFieldSaaS.UI.Services.Feedback;

public static class FeedbackHandlingExtensions
{
    public static async Task<FeedbackHandleResult> HandleFeedbackAsync(
        this HttpContext http,
        IFeedbackWriter writer,
        FeedbackEntry entry,
        ILogger logger,
        CancellationToken ct = default)
    {
        if (entry is null)
            return FeedbackHandleResult.Fail("Feedback payload is missing.");

        // message validation
        var msg = (entry.Message ?? string.Empty).Trim();
        if (msg.Length < 5)
            return FeedbackHandleResult.Fail("Please enter a bit more detail (at least 5 characters).");

        if (msg.Length > 3000)
            return FeedbackHandleResult.Fail("Feedback is too long (max 3000 characters).");

        // rating validation (optional)
        if (entry.Rating.HasValue && (entry.Rating.Value < 1 || entry.Rating.Value > 5))
            return FeedbackHandleResult.Fail("Rating must be between 1 and 5.");

        // pageKey fallback (in case caller forgot)
        if (string.IsNullOrWhiteSpace(entry.PageKey))
            entry = entry.WithPageKey("Unknown");

        try
        {
            await writer.WriteAsync(entry, ct);
            return FeedbackHandleResult.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Feedback write failed. pageKey={PageKey} path={Path}",
                entry.PageKey, http.Request?.Path.Value);

            return FeedbackHandleResult.Fail("Sorry—something went wrong while saving your feedback. Please try again.");
        }
    }

    // helper to avoid changing FeedbackEntry to record
    private static FeedbackEntry WithPageKey(this FeedbackEntry e, string pageKey)
        => new FeedbackEntry
        {
            PageKey = pageKey,
            Email = e.Email,
            Message = e.Message,
            Type = e.Type,
            Rating = e.Rating,
            IncludeSnapshot = e.IncludeSnapshot,
            Snapshot = e.Snapshot,
            SnapshotLabel = e.SnapshotLabel,
            PagePath = e.PagePath,
            UserAgent = e.UserAgent,
            RemoteIp = e.RemoteIp
        };
}

