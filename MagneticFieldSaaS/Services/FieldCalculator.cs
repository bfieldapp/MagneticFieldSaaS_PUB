using MagneticFieldSaaS.Models;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace MagneticFieldSaaS.Services
{
    public interface IFieldCalculator
    {
        FieldResponse ComputeHelixField(HelixFieldRequest request);
        FieldResponse ComputeRectangularFrameField(RectangularFrameRequest request);
        FieldResponse ComputeRectangularFrameRibbonField(RectangularFrameRibbonRequest request);
        FieldResponse ComputeDoubleCylinderField(DoubleCylinderRequest request);
        FieldResponse ComputeArchimedesSpiralField(ArchimedesSpiralFieldRequest request);
        FieldResponse ComputeHelmholtzRingsField(HelmholtzRingsFieldRequest request);
    }

    public class FieldCalculator : IFieldCalculator
    {

        private readonly ILogger<FieldCalculator> _logger;
        private static readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = false };

        public FieldCalculator(ILogger<FieldCalculator> logger)
        {
            _logger = logger;
        }

        private static int EnsureEvenAtLeast(int n, int minEven = 2)
        {
            if (n < minEven) n = minEven;
            if (n % 2 == 1) n++;
            return n;
        }

        /// <summary>
        /// Composite Simpson's rule for ∫[a,b] f(x) dx.
        /// n must be even; this method enforces it.
        /// </summary>
        private static double SimpsonIntegrate(Func<double, double> f, double a, double b, int nSteps)
        {


            return 0.0;
        }


        //-----------------------------------HelixField-----------------------------------------
        public FieldResponse ComputeHelixField(HelixFieldRequest request)
        {
                var result = new FieldResponse
                {
                    Bx = 0.0,
                    By = 0.0,
                    Bz = 0.0
                };

                return result;

        }


        public FieldResponse ComputeRectangularFrameField(RectangularFrameRequest request)
        {
            var result = new FieldResponse
            {
                Bx = 0.0,
                By = 0.0,
                Bz = 0.0
            };

            return result;
        }

        public FieldResponse ComputeRectangularFrameRibbonField(RectangularFrameRibbonRequest request)
        {
            var result = new FieldResponse
            {
                Bx = 0.0,
                By = 0.0,
                Bz = 0.0
            };

            return result;
        }

        public FieldResponse ComputeDoubleCylinderField(DoubleCylinderRequest request)
        {
            var result = new FieldResponse
            {
                Bx = 0.0,
                By = 0.0,
                Bz = 0.0
            };

            return result;
        }

        public FieldResponse ComputeArchimedesSpiralField(ArchimedesSpiralFieldRequest request)
        {
            var result = new FieldResponse
            {
                Bx = 0.0,
                By = 0.0,
                Bz = 0.0
            };

            return result;
        }
        public FieldResponse ComputeHelmholtzRingsField(HelmholtzRingsFieldRequest request)
        {
            var result = new FieldResponse
            {
                Bx = 0.0,
                By = 0.0,
                Bz = 0.0
            };

            return result;
        }


    }
}
