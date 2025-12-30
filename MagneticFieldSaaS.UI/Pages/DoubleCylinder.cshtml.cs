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
    public class DoubleCylinderModel : BaseFeedbackPageModel<DoubleCylinderRequest>
    {
        private readonly IFieldApiClient _fieldApiClient;
        private readonly IModelDescriptionProvider _descriptions;

        public ModelDescription? Description { get; private set; }
        public DoubleCylinderModel(
            IFieldApiClient fieldApiClient,
            IFeedbackWriter feedbackWriter,
            ILogger<DoubleCylinderModel> logger, 
            IModelDescriptionProvider descriptions)
            : base(feedbackWriter, logger)
        {
            _fieldApiClient = fieldApiClient;
            _descriptions = descriptions;
        }

        [BindProperty]
        public DoubleCylinderRequest Input { get; set; } = new();

        public FieldResponse? Result { get; private set; }

        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            Description = _descriptions.Get("DoubleCylinder");

            if (Request.Query.ContainsKey("CurrentI"))
            {
                var q = Request.Query;
                var ci = System.Globalization.CultureInfo.InvariantCulture;

                Input.CurrentI = double.Parse(q["CurrentI"], ci);
                Input.H = double.Parse(q["H"], ci);
                Input.InnerRadius = double.Parse(q["InnerRadius"], ci);
                Input.OuterRadius = double.Parse(q["OuterRadius"], ci);

                Input.MoveX = double.Parse(q["MoveX"], ci);
                Input.MoveY = double.Parse(q["MoveY"], ci);
                Input.MoveZ = double.Parse(q["MoveZ"], ci);

                Input.X = double.Parse(q["X"], ci);
                Input.Y = double.Parse(q["Y"], ci);
                Input.Z = double.Parse(q["Z"], ci);

                Input.Steps = int.Parse(q["Steps"], ci);
                return;
            }

            //Input.CurrentI = 230.0;
            //Input.H = 1.5;
            //Input.InnerRadius = 2.5;
            //Input.OuterRadius = 4.0;

            //Input.MoveX = 0.0;
            //Input.MoveY = 0.0;
            //Input.MoveZ = 0.0;

            //Input.X = 0.0;
            //Input.Y = 0.0;
            //Input.Z = 0.75;

            //Input.Steps = 2000;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Description = _descriptions.Get("DoubleCylinder");

            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fix validation errors.";
                return Page();
            }

            try
            {
                Result = await _fieldApiClient.ComputeDoubleCylinderAsync(Input);

                if (Result == null)
                {
                    ErrorMessage = "API call failed or returned no data.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error calling API: {ex.Message}";
            }

            return Page();
        }

        public async Task<IActionResult> OnPostFeedbackAsync()
        {
            return await HandleFeedbackAsync(Input, "DoubleCylinder");
        }


    }
}

