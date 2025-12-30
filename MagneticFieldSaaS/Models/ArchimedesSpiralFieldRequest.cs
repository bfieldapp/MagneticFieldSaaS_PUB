namespace MagneticFieldSaaS.Models
{
    public class ArchimedesSpiralFieldRequest
    {
        public double CurrentI { get; set; }

        // r(α) = a + s*α/(2π)
        public double A { get; set; }          // начальный радиус
        public double S { get; set; }          // расстояние между витками (шаг в радиальном смысле)

        public double TStart { get; set; } // α1
        public double TEnd { get; set; }   // α2
        public int Steps { get; set; }         // шаги Симпсона (чётное)

        // сдвиг спирали в пространстве
        public double MoveX { get; set; }
        public double MoveY { get; set; }
        public double MoveZ { get; set; }

        // точка наблюдения
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

}
