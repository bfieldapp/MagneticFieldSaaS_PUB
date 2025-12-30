using System.ComponentModel.DataAnnotations;

namespace MagneticFieldSaaS.UI.Models;

public class ArchimedesSpiralFieldRequest : IValidatableObject
{
  //  [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
    public double CurrentI { get; set; } = 1.0;

    // r(α) = a + s*α/(2π)
    [Range(0.0, double.MaxValue, ErrorMessage = "A must be >= 0.")]
    public double A { get; set; } = 0.5;

    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "S must be > 0.")]
    public double S { get; set; } = 0.8;

    public double TStart { get; set; } = 0.0;

    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "TEnd must be > 0.")]
    public double TEnd { get; set; } = 6 * Math.PI;

    [Range(2, 3000, ErrorMessage = "Steps must be >= 2 and <= 3000.")]
    public int Steps { get; set; } = 2000;

    // offset
    public double MoveX { get; set; } = 0.0;
    public double MoveY { get; set; } = 0.0;
    public double MoveZ { get; set; } = 0.0;

    // observation point
    public double X { get; set; } = 1.0;
    public double Y { get; set; } = 0.5;
    public double Z { get; set; } = 0.5;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TEnd <= TStart)
            yield return new ValidationResult("TEnd must be greater than TStart.", new[] { nameof(TEnd), nameof(TStart) });

        if (Steps % 2 != 0)
            yield return new ValidationResult("Steps must be an even number for Simpson's rule.", new[] { nameof(Steps) });
    }
}
