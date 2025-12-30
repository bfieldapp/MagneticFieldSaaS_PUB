namespace MagneticFieldSaaS.UI.Models
{
    public class FieldResponse
    {
        public double Bx { get; set; }
        public double By { get; set; }
        public double Bz { get; set; }
        public double B => Math.Sqrt(Bx * Bx + By * By + Bz * Bz);
    }
}

