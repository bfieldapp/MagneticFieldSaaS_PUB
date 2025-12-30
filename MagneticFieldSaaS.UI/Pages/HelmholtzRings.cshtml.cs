using System.Text;
using System.Text.Json;
using MagneticFieldSaaS.UI.Models;
using MagneticFieldSaaS.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MagneticFieldSaaS.UI.Services.Feedback;
using MagneticFieldSaaS.UI.Pages.Infrastructure;
using MagneticFieldSaaS.UI.Services.Content;

namespace MagneticFieldSaaS.UI.Pages
{
    public class HelmholtzRingsModel : BaseFeedbackPageModel<HelmholtzRingsFieldRequest>
    {
        private readonly IFieldApiClient _fieldApiClient;
        private readonly IModelDescriptionProvider _descriptions;

        public ModelDescription? Description { get; private set; }

        public HelmholtzRingsModel(
            IFieldApiClient fieldApiClient,
            IFeedbackWriter feedbackWriter,
            ILogger<HelmholtzRingsModel> logger, 
            IModelDescriptionProvider descriptions)
            : base(feedbackWriter, logger)
        {
            _fieldApiClient = fieldApiClient;
            _descriptions = descriptions;
        }

        [BindProperty]
        public HelmholtzRingsFieldRequest Input { get; set; } = new();

        public FieldResponse? Result { get; private set; }

        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
        	Description = _descriptions.Get("HelmholtzRings");
        	
            if (!Request.Query.ContainsKey("CurrentI"))
                return;

            var q = Request.Query;
            var ci = System.Globalization.CultureInfo.InvariantCulture;

            Input.CurrentI = double.Parse(q["CurrentI"], ci);
            Input.Radius = double.Parse(q["Radius"], ci);
            Input.Width = double.Parse(q["Width"], ci);
            Input.Steps = int.Parse(q["Steps"], ci);

            Input.X = double.Parse(q["X"], ci);
            Input.Y = double.Parse(q["Y"], ci);
            Input.Z = double.Parse(q["Z"], ci);

            if (q.ContainsKey("MoveX")) Input.MoveX = double.Parse(q["MoveX"], ci);
            if (q.ContainsKey("MoveY")) Input.MoveY = double.Parse(q["MoveY"], ci);
            if (q.ContainsKey("MoveZ")) Input.MoveZ = double.Parse(q["MoveZ"], ci);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Description = _descriptions.Get("HelmholtzRings");

            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fix validation errors.";
                return Page();
            }

            Result = await _fieldApiClient.ComputeHelmholtzRingsAsync(Input);
            if (Result == null)
                ErrorMessage = "API call failed or returned no data.";

            return Page();
        }
        public async Task<IActionResult> OnPostFeedbackAsync()
        {
            return await HandleFeedbackAsync(Input, "HelmholtzRings");
        }
    }
}
