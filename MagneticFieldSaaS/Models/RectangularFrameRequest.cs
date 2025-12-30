namespace MagneticFieldSaaS.Models
{
    public class RectangularFrameRequest
    {
        public double CurrentI { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        //public int Steps { get; set; } = 4000;
    }
}

