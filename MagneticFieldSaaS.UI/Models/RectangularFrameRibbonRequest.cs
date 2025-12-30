using System.ComponentModel.DataAnnotations;

namespace MagneticFieldSaaS.UI.Models
{
    public class RectangularFrameRibbonRequest
    {
      //  [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double CurrentI { get; set; } = 1000.0;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double A { get; set; } = 2.0;
        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double B { get; set; } = 5.0;
        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double C { get; set; } = 6;


        public double MoveX { get; set; } = -1.0;
        public double MoveY { get; set; } = -2.5;
        public double MoveZ { get; set; } = -3.0;
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }
}

