using System.ComponentModel.DataAnnotations;

namespace MagneticFieldSaaS.UI.Models;

public class HelmholtzRingsFieldRequest : IValidatableObject
{
  //  [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
    public double CurrentI { get; set; } = 1.0;

    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Radius must be > 0.")]
    public double Radius { get; set; } = 2.0;

    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Width must be > 0.")]
    public double Width { get; set; } = 0.3;

    [Range(2, 3000, ErrorMessage = "Steps must be >= 2 and <= 3000.")]
    public int Steps { get; set; } = 2000;

    public double MoveX { get; set; } = 0.0;
    public double MoveY { get; set; } = 0.0;
    public double MoveZ { get; set; } = 0.0;

    public double X { get; set; } = 0.5;
    public double Y { get; set; } = 0.3;
    public double Z { get; set; } = 0.7;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Steps % 2 != 0)
            yield return new ValidationResult("Steps must be an even number for Simpson's rule.", new[] { nameof(Steps) });
    }
}
