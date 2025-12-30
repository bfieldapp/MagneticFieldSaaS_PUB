using System.ComponentModel.DataAnnotations;

namespace MagneticFieldSaaS.UI.Models
{
    public class RectangularFrameRequest
    {
    //    [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double CurrentI { get; set; } = 1.0;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double Width { get; set; } = 2;

        [Range(double.Epsilon, double.MaxValue, ErrorMessage = "Current must be > 0.")]
        public double Height { get; set; } = 6;

        public double MoveX { get; set; } = -1.0;
        public double MoveY { get; set; } = -3.0;
        public double MoveZ { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
       
    }
}

