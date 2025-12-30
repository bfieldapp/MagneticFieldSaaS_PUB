using System.Text.Json;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace MagneticFieldSaaS.UI.Services.Content;

public sealed class JsonModelDescriptionProvider : IModelDescriptionProvider
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<JsonModelDescriptionProvider> _logger;

    private readonly object _lock = new();
    private Dictionary<string, ModelDescription> _cache = new(StringComparer.OrdinalIgnoreCase);
    private bool _loaded;

    private const string RelativePath = "App_Data/model-descriptions.json";

    public JsonModelDescriptionProvider(IWebHostEnvironment env, ILogger<JsonModelDescriptionProvider> logger)
    {
        _env = env;
        _logger = logger;

        // Auto reload when file changes
        var fileProvider = new PhysicalFileProvider(_env.ContentRootPath);
        ChangeToken.OnChange(
            () => fileProvider.Watch(RelativePath),
            () =>
            {
                _logger.LogInformation("Model descriptions JSON changed, reloading...");
                Reload();
            });
    }

    public ModelDescription? Get(string key)
    {
        EnsureLoaded();
        lock (_lock)
        {
            _cache.TryGetValue(key, out var desc);
            return desc;
        }
    }

    private void EnsureLoaded()
    {
        if (_loaded) return;
        lock (_lock)
        {
            if (_loaded) return;
            ReloadLocked();
            _loaded = true;
        }
    }

    private void Reload()
    {
        lock (_lock)
        {
            ReloadLocked();
            _loaded = true;
        }
    }

    private void ReloadLocked()
    {
        var fullPath = Path.Combine(_env.ContentRootPath, RelativePath);

        if (!File.Exists(fullPath))
        {
            _logger.LogWarning("Model descriptions file not found: {Path}", fullPath);
            _cache = new(StringComparer.OrdinalIgnoreCase);
            return;
        }

        var json = File.ReadAllText(fullPath);
        var data = JsonSerializer.Deserialize<Dictionary<string, ModelDescription>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        _cache = data ?? new Dictionary<string, ModelDescription>(StringComparer.OrdinalIgnoreCase);
        _logger.LogInformation("Loaded {Count} model descriptions.", _cache.Count);
    }
}
