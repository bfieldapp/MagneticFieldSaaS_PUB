namespace MagneticFieldSaaS.UI.Services.Feedback;

public interface IFeedbackWriter
{
    Task WriteAsync(FeedbackEntry entry, CancellationToken cancellationToken = default);
}

