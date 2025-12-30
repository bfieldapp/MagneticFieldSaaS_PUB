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
    public class RectangularFrameRibbonModel : BaseFeedbackPageModel<RectangularFrameRibbonRequest>
    {
        private readonly IFieldApiClient _fieldApiClient;
        private readonly IModelDescriptionProvider _descriptions;

        public ModelDescription? Description { get; private set; }
        
        public RectangularFrameRibbonModel(
            IFieldApiClient fieldApiClient,
            IFeedbackWriter feedbackWriter,
            ILogger<RectangularFrameRibbonModel> logger, 
            IModelDescriptionProvider descriptions)
            : base(feedbackWriter, logger)
        {
            _fieldApiClient = fieldApiClient;
            _descriptions = descriptions;
        }


        [BindProperty]
        public RectangularFrameRibbonRequest Input { get; set; } = new();

        public FieldResponse? Result { get; private set; }

        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
            Description = _descriptions.Get("RectangularFrameRibbon");

            if (Request.Query.ContainsKey("CurrentI"))
            {
                var q = Request.Query;
                var ci = System.Globalization.CultureInfo.InvariantCulture;

                Input.CurrentI = double.Parse(q["CurrentI"], ci);
                Input.A = double.Parse(q["A"], ci);
                Input.B = double.Parse(q["B"], ci);
                Input.C = double.Parse(q["C"], ci);

                Input.MoveX = double.Parse(q["MoveX"], ci);
                Input.MoveY = double.Parse(q["MoveY"], ci);
                Input.MoveZ = double.Parse(q["MoveZ"], ci);

                Input.X = double.Parse(q["X"], ci);
                Input.Y = double.Parse(q["Y"], ci);
                Input.Z = double.Parse(q["Z"], ci);
                return;
            }

            //Input.CurrentI = 1000.0;

            //Input.A = 2.0;
            //Input.B = 5.0;
            //Input.C = 6;

            //Input.MoveX = -1.0;
            //Input.MoveY = -2.5;
            //Input.MoveZ = -3.0;

            //Input.X = 0.0;
            //Input.Y = 0.0;
            //Input.Z = 0.0;
        }


        public async Task<IActionResult> OnPostAsync()
        {
            Description = _descriptions.Get("RectangularFrameRibbon");

            if (!ModelState.IsValid)
            {
                ErrorMessage = "Please fix validation errors.";
                return Page();
            }

            try
            {
                Result = await _fieldApiClient.ComputeRectangularFrameRibbonAsync(Input);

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
            return await HandleFeedbackAsync(Input, "RectangularFrameRibbon");
        }


    }
}

