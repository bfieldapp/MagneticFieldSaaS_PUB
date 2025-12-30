using System.ComponentModel.DataAnnotations;

namespace MagneticFieldSaaS.UI.Models
{
    public class HelixFieldRequest : IValidatableObject
    {
        //  [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double CurrentI { get; set; } = 1;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double Radius { get; set; } = 2.0;
        public double K { get; set; } = 0.5;
        //[DisplayName("tStart")]
        public double TStart { get; set; }=0.0;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "TEnd must be > 0.")]
        public double TEnd { get; set; } = 2 * Math.PI;

        [Range(2, 3000, ErrorMessage = "Steps must be >= 2 and <= 3000.")]
        public int Steps { get; set; } = 2000;
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TEnd <= TStart)
                yield return new ValidationResult("TEnd must be greater than TStart.", new[] { nameof(TEnd), nameof(TStart) });

            if (Steps % 2 != 0)
                yield return new ValidationResult("Steps must be an even number for Simpson's rule.", new[] { nameof(Steps) });
        }
    }
}

