namespace MagneticFieldSaaS.Models
{
    public class DoubleCylinderRequest
    {
        public double CurrentI { get; set; }
        public double H { get; set; }
        public double InnerRadius { get; set; }
        public double OuterRadius { get; set; }
        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public int Steps { get; set; } = 2000;
    }
}

