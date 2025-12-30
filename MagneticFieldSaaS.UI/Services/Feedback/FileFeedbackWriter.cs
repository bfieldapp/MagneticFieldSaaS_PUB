using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace MagneticFieldSaaS.UI.Services.Feedback;

public sealed class FileFeedbackWriter : IFeedbackWriter
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<FileFeedbackWriter> _logger;

    // Чтобы параллельные запросы не перемешивали строки в одном файле
    private static readonly SemaphoreSlim _mutex = new(1, 1);

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public FileFeedbackWriter(IWebHostEnvironment env, ILogger<FileFeedbackWriter> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task WriteAsync(FeedbackEntry entry, CancellationToken cancellationToken = default)
    {
        if (entry is null) throw new ArgumentNullException(nameof(entry));

        var pageKey = SanitizeKey(entry.PageKey);
        if (string.IsNullOrWhiteSpace(pageKey))
            pageKey = "Unknown";

        var message = (entry.Message ?? string.Empty).Trim();
        if (message.Length < 5)
            throw new InvalidOperationException("Feedback message is too short.");

        var dir = Path.Combine(_env.ContentRootPath, "App_Data", "feedback");
        Directory.CreateDirectory(dir);

        var filePath = Path.Combine(dir, $"{pageKey}_feedback.txt");

        var sb = new StringBuilder();
        sb.AppendLine("------------------------------------------------------------");
        sb.AppendLine($"UTC: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"PageKey: {pageKey}");

        sb.AppendLine($"Type: {entry.Type}");

        if (entry.Rating.HasValue)
            sb.AppendLine($"Rating: {entry.Rating.Value}/5");


        if (!string.IsNullOrWhiteSpace(entry.PagePath))
            sb.AppendLine($"Path: {entry.PagePath}");

        if (!string.IsNullOrWhiteSpace(entry.RemoteIp))
            sb.AppendLine($"IP: {entry.RemoteIp}");

        if (!string.IsNullOrWhiteSpace(entry.UserAgent))
            sb.AppendLine($"UserAgent: {entry.UserAgent}");

        if (!string.IsNullOrWhiteSpace(entry.Email))
            sb.AppendLine($"Email: {entry.Email.Trim()}");

        sb.AppendLine("Message:");
        sb.AppendLine(message.Replace("\r\n", "\n").Replace("\r", "\n"));

        if (entry.IncludeSnapshot && entry.Snapshot != null)
        {
            sb.AppendLine();
            sb.AppendLine($"{entry.SnapshotLabel}Snapshot (JSON):");
            sb.AppendLine(JsonSerializer.Serialize(entry.Snapshot, _jsonOptions));
        }

        sb.AppendLine();

        await _mutex.WaitAsync(cancellationToken);
        try
        {
            await File.AppendAllTextAsync(filePath, sb.ToString(), Encoding.UTF8, cancellationToken);
        }
        finally
        {
            _mutex.Release();
        }

        _logger.LogInformation("Feedback saved: pageKey={PageKey} file={FilePath}", pageKey, filePath);
    }

    private static string SanitizeKey(string? key)
    {
        key ??= string.Empty;
        key = key.Trim();

        // Разрешаем буквы/цифры/_/-
        var chars = key.Where(ch => char.IsLetterOrDigit(ch) || ch == '_' || ch == '-').ToArray();
        return new string(chars);
    }
}

