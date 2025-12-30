namespace MagneticFieldSaaS.Models
{
    public class HelmholtzRingsFieldRequest
    {
        public double CurrentI { get; set; }

        public double Radius { get; set; } // r
        public double Width { get; set; } // w

        public int Steps { get; set; }     // шаги Симпсона по α

        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }

        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

}
