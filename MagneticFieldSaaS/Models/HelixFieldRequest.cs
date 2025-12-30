namespace MagneticFieldSaaS.Models
{
    public class HelixFieldRequest
    {
        public double CurrentI { get; set; }
        public double Radius { get; set; }
        public double K { get; set; }
        public double TStart { get; set; }
        public double TEnd { get; set; }
        public int Steps { get; set; } = 2000;
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }
    }
}
