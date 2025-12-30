namespace MagneticFieldSaaS.UI.Models;

public sealed class FeedbackBoxModel
{
    public FeedbackBoxModel(string pageKey, object? snapshot, string snapshotPrefix = "Input", string handler = "Feedback")
    {
        PageKey = pageKey;
        Snapshot = snapshot;
        SnapshotPrefix = snapshotPrefix;
        Handler = handler;
    }

    public string PageKey { get; }
    public object? Snapshot { get; }          // например Model.Input
    public string SnapshotPrefix { get; }     // "Input"
    public string Handler { get; }            // "Feedback" -> asp-page-handler="Feedback"

    // UI-настройки (можно расширять позже)
    public int MaxLength { get; init; } = 3000;
    public bool ShowEmail { get; init; } = true;
    public bool DefaultIncludeSnapshot { get; init; } = true;
}
