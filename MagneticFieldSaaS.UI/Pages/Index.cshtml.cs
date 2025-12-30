using Microsoft.AspNetCore.Mvc.RazorPages;
using MagneticFieldSaaS.UI.Services.Content;

namespace MagneticFieldSaaS.UI.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IModelDescriptionProvider _descriptions;

    public IndexModel(
        ILogger<IndexModel> logger,
        IModelDescriptionProvider descriptions)
    {
        _logger = logger;
        _descriptions = descriptions;
    }

    // ? ????????????? ?????? ??? DASHBOARD
    public IReadOnlyList<(string Key, ModelDescription Description)> Models { get; private set; }
        = Array.Empty<(string, ModelDescription)>();

    public void OnGet()
    {
        // ?? ???????????? ?????, ??? ???????? ???????
        var orderedKeys = new[]
        {
            "Helix",
            "DoubleCylinder",
            "RectangularFrame",
            "RectangularFrameRibbon",
            "ArchimedesSpiral",
            "HelmholtzRings"
        };

        var list = new List<(string, ModelDescription)>();

        foreach (var key in orderedKeys)
        {
            var desc = _descriptions.Get(key);
            if (desc != null)
            {
                list.Add((key, desc));
            }
            else
            {
                _logger.LogWarning("Model description not found for key '{Key}'", key);
            }
        }

        Models = list;
    }
}
