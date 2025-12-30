using System.ComponentModel.DataAnnotations;

namespace MagneticFieldSaaS.UI.Models
{
    public class DoubleCylinderRequest : IValidatableObject
    {
        // [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double CurrentI { get; set; } = -230.0;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "H > 0.")]
        public double H { get; set; } = 1.5;

        [Range(0, double.MaxValue, ErrorMessage = "InnerRadius be >= 0.")]
        public double InnerRadius { get; set; } =0;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "OuterRadius > 0.")]
        public double OuterRadius { get; set; } = 4.0;
        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }
        public double X { get; set; } = 1;
        public double Y { get; set; } = 2;
        public double Z { get; set; } = 3;
        [Range(2, 3000, ErrorMessage = "Steps must be >= 2 and <= 3000.")]
        public int Steps { get; set; } = 2000;
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (OuterRadius <= InnerRadius)
                yield return new ValidationResult("OuterRadius must be greater than InnerRadius.", new[] { nameof(OuterRadius), nameof(InnerRadius) });

            if (Steps % 2 != 0)
                yield return new ValidationResult("Steps must be an even number for Simpson's rule.", new[] { nameof(Steps) });
        }
    }
}

