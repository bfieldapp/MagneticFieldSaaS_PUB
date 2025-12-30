using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MagneticFieldSaaS.UI.Services.Feedback;

namespace MagneticFieldSaaS.UI.Pages.Infrastructure;

/// <summary>
/// Base Razor PageModel that provides feedback functionality.
/// </summary>
public abstract class BaseFeedbackPageModel<TInput> : PageModel
    where TInput : class
{
    private readonly IFeedbackWriter _feedbackWriter;
    private readonly ILogger _logger;

    protected BaseFeedbackPageModel(
        IFeedbackWriter feedbackWriter,
        ILogger logger)
    {
        _feedbackWriter = feedbackWriter;
        _logger = logger;
    }

    // ===== Bind properties used by _FeedbackBox =====

    [BindProperty]
    public string? FeedbackMessage { get; set; }

    [BindProperty]
    public string? FeedbackEmail { get; set; }

    [BindProperty]
    public bool IncludeInputSnapshot { get; set; } = true;

    [BindProperty]
    public string? PageKey { get; set; }

    [BindProperty]
    public FeedbackType FeedbackType { get; set; } = FeedbackType.Feature;

    [BindProperty]
    public int? Rating { get; set; }


    // ===== UI messages =====

    [TempData]
    public string? FeedbackSuccess { get; set; }

    [TempData]
    public string? FeedbackError { get; set; }

    // ===== Main handler =====

    protected async Task<IActionResult> HandleFeedbackAsync(
        TInput input,
        string defaultPageKey)
    {
        // Build entry from bound fields
        var entry = new FeedbackEntry
        {
            PageKey = string.IsNullOrWhiteSpace(PageKey) ? defaultPageKey : PageKey!,
            Email = FeedbackEmail,
            Message = (FeedbackMessage ?? string.Empty).Trim(),

            Type = FeedbackType,          // если ты уже добавил
            Rating = Rating,              // если ты уже добавил

            IncludeSnapshot = IncludeInputSnapshot,
            Snapshot = IncludeInputSnapshot ? input : null,
            SnapshotLabel = "Input",

            PagePath = Request?.Path.Value,
            UserAgent = Request?.Headers.UserAgent.ToString(),
            RemoteIp = HttpContext?.Connection?.RemoteIpAddress?.ToString()
        };

        var result = await HttpContext.HandleFeedbackAsync(_feedbackWriter, entry, _logger);

        if (!result.IsSuccess)
        {
            FeedbackError = result.ErrorMessage;
            return Page();
        }

        FeedbackSuccess = "Thank you! Your feedback has been received and will be reviewed.";
        return RedirectToPage();
    }

}

