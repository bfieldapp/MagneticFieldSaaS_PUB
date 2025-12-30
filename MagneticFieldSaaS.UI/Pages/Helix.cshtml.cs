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
    public class HelixModel : BaseFeedbackPageModel<HelixFieldRequest>
    {
        private readonly IFieldApiClient _fieldApiClient;
        private readonly IModelDescriptionProvider _descriptions;

        public ModelDescription? Description { get; private set; }

        public HelixModel(
            IFieldApiClient fieldApiClient,
            IFeedbackWriter feedbackWriter,
            ILogger<HelixModel> logger, 
            IModelDescriptionProvider descriptions)
            : base(feedbackWriter, logger)
        {
            _fieldApiClient = fieldApiClient;
            _descriptions = descriptions;
        }


        [BindProperty]
        public HelixFieldRequest Input { get; set; } = new();

        public FieldResponse? Result { get; private set; }

        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            Description = _descriptions.Get("Helix");

            if (Request.Query.ContainsKey("CurrentI"))
            {
                var q = Request.Query;
                var ci = System.Globalization.CultureInfo.InvariantCulture;

                Input.CurrentI = double.Parse(q["CurrentI"], ci);
                Input.Radius = double.Parse(q["Radius"], ci);
                Input.K = double.Parse(q["K"], ci);
                Input.TStart = double.Parse(q["TStart"], ci);
                Input.TEnd = double.Parse(q["TEnd"], ci);
                Input.Steps = int.Parse(q["Steps"], ci);
                Input.X = double.Parse(q["X"], ci);
                Input.Y = double.Parse(q["Y"], ci);
                Input.Z = double.Parse(q["Z"], ci);

                // новые поля сдвига винта (если в query нет — оставим дефолтные 0.0)
                if (q.ContainsKey("MoveX"))
                    Input.MoveX = double.Parse(q["MoveX"], ci);
                if (q.ContainsKey("MoveY"))
                    Input.MoveY = double.Parse(q["MoveY"], ci);
                if (q.ContainsKey("MoveZ"))
                    Input.MoveZ = double.Parse(q["MoveZ"], ci);

                return;
            }

            //Input.CurrentI = 1.0;
            //Input.Radius = 2.0;
            //Input.K = 0.5;
            //Input.TStart = 0.0;
            //Input.TEnd = 2 * Math.PI;
            //Input.Steps = 2000;
            //Input.X = 0.0;
            //Input.Y = 0.0;
            //Input.Z = 0.0;

            
            //Input.MoveX = 0.0;
            //Input.MoveY = 0.0;
            //Input.MoveZ = 0.0;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Description = _descriptions.Get("Helix");

            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fix validation errors.";
                return Page();
            }

            try
            {
                Result = await _fieldApiClient.ComputeHelixAsync(Input);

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
            return await HandleFeedbackAsync(Input, "Helix");
        }


    }
}

