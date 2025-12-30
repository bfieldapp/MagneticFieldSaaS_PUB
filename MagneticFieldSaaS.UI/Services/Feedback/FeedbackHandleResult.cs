namespace MagneticFieldSaaS.UI.Services.Feedback;

public sealed class FeedbackHandleResult
{
    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }

    private FeedbackHandleResult(bool ok, string? error)
    {
        IsSuccess = ok;
        ErrorMessage = error;
    }

    public static FeedbackHandleResult Success() => new(true, null);
    public static FeedbackHandleResult Fail(string error) => new(false, error);
}
