using MagneticFieldSaaS.Services;
using MagneticFieldSaaS.UI.Models;

namespace MagneticFieldSaaS.UI.Services
{
    /// <summary>
    /// In-process implementation of IFieldApiClient:
    /// calls FieldCalculator directly (no HTTP).
    /// </summary>
    public sealed class LocalFieldApiClient : IFieldApiClient
    {
        private readonly IFieldCalculator _calculator;

        public LocalFieldApiClient(IFieldCalculator calculator)
        {
            _calculator = calculator;
        }

        public Task<FieldResponse?> ComputeHelixAsync(HelixFieldRequest request, CancellationToken cancellationToken = default)
        {
            // UI request model == API request model? If not, map here.
            var apiReq = new MagneticFieldSaaS.Models.HelixFieldRequest
            {
                CurrentI = request.CurrentI,
                Radius = request.Radius,
                K = request.K,
                TStart = request.TStart,
                TEnd = request.TEnd,
                Steps = request.Steps,
                X = request.X,
                Y = request.Y,
                Z = request.Z,
                MoveX = request.MoveX,
                MoveY = request.MoveY,
                MoveZ = request.MoveZ
            };

            var apiRes = _calculator.ComputeHelixField(apiReq);

            return Task.FromResult<FieldResponse?>(new FieldResponse
            {
                Bx = apiRes.Bx,
                By = apiRes.By,
                Bz = apiRes.Bz,
                //B = apiRes.B
            });
        }

        public Task<FieldResponse?> ComputeDoubleCylinderAsync(DoubleCylinderRequest request, CancellationToken cancellationToken = default)
        {
            var apiReq = new MagneticFieldSaaS.Models.DoubleCylinderRequest
            {
                CurrentI = request.CurrentI,
                H = request.H,
                InnerRadius = request.InnerRadius,
                OuterRadius = request.OuterRadius,
                Steps = request.Steps,
                X = request.X,
                Y = request.Y,
                Z = request.Z,
                MoveX = request.MoveX,
                MoveY = request.MoveY,
                MoveZ = request.MoveZ
            };

            var apiRes = _calculator.ComputeDoubleCylinderField(apiReq);

            return Task.FromResult<FieldResponse?>(new FieldResponse
            {
                Bx = apiRes.Bx,
                By = apiRes.By,
                Bz = apiRes.Bz,
                //B = apiRes.B
            });
        }

        public Task<FieldResponse?> ComputeRectangularFrameAsync(RectangularFrameRequest request, CancellationToken cancellationToken = default)
        {
            var apiReq = new MagneticFieldSaaS.Models.RectangularFrameRequest
            {
                CurrentI = request.CurrentI,
                Width = request.Width,
                Height = request.Height,
                X = request.X,
                Y = request.Y,
                Z = request.Z,
                MoveX = request.MoveX,
                MoveY = request.MoveY,
                MoveZ = request.MoveZ
            };

            var apiRes = _calculator.ComputeRectangularFrameField(apiReq);

            return Task.FromResult<FieldResponse?>(new FieldResponse
            {
                Bx = apiRes.Bx,
                By = apiRes.By,
                Bz = apiRes.Bz,
                //B = apiRes.B
            });
        }

        public Task<FieldResponse?> ComputeRectangularFrameRibbonAsync(RectangularFrameRibbonRequest request, CancellationToken cancellationToken = default)
        {
            var apiReq = new MagneticFieldSaaS.Models.RectangularFrameRibbonRequest
            {
                CurrentI = request.CurrentI,
                A = request.A,
                B = request.B,
                C = request.C,
                X = request.X,
                Y = request.Y,
                Z = request.Z,
                MoveX = request.MoveX,
                MoveY = request.MoveY,
                MoveZ = request.MoveZ
            };

            var apiRes = _calculator.ComputeRectangularFrameRibbonField(apiReq);

            return Task.FromResult<FieldResponse?>(new FieldResponse
            {
                Bx = apiRes.Bx,
                By = apiRes.By,
                Bz = apiRes.Bz,
                //B = apiRes.B
            });
        }

        public Task<FieldResponse?> ComputeArchimedesSpiralAsync(ArchimedesSpiralFieldRequest request, CancellationToken cancellationToken = default)
        {
            var apiReq = new MagneticFieldSaaS.Models.ArchimedesSpiralFieldRequest
            {
                CurrentI = request.CurrentI,
                A = request.A,
                S = request.S,
                TStart = request.TStart,
                TEnd = request.TEnd,
                Steps = request.Steps,
                X = request.X,
                Y = request.Y,
                Z = request.Z,
                MoveX = request.MoveX,
                MoveY = request.MoveY,
                MoveZ = request.MoveZ
            };

            var apiRes = _calculator.ComputeArchimedesSpiralField(apiReq);

            return Task.FromResult<FieldResponse?>(new FieldResponse
            {
                Bx = apiRes.Bx,
                By = apiRes.By,
                Bz = apiRes.Bz,
                //B = apiRes.B
            });
        }

        public Task<FieldResponse?> ComputeHelmholtzRingsAsync(HelmholtzRingsFieldRequest request, CancellationToken cancellationToken = default)
        {
            var apiReq = new MagneticFieldSaaS.Models.HelmholtzRingsFieldRequest
            {
                CurrentI = request.CurrentI,
                Radius = request.Radius,
                Width = request.Width,
                Steps = request.Steps,
                X = request.X,
                Y = request.Y,
                Z = request.Z,
                MoveX = request.MoveX,
                MoveY = request.MoveY,
                MoveZ = request.MoveZ
            };

            var apiRes = _calculator.ComputeHelmholtzRingsField(apiReq);

            return Task.FromResult<FieldResponse?>(new FieldResponse
            {
                Bx = apiRes.Bx,
                By = apiRes.By,
                Bz = apiRes.Bz,
                //B = apiRes.B
            });
        }
    }
}

