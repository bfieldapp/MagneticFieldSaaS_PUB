using MagneticFieldSaaS.UI.Models;

namespace MagneticFieldSaaS.UI.Services
{
    public interface IFieldApiClient
    {
        Task<FieldResponse?> ComputeHelixAsync(HelixFieldRequest request, CancellationToken cancellationToken = default);
        Task<FieldResponse?> ComputeDoubleCylinderAsync(DoubleCylinderRequest request, CancellationToken cancellationToken = default);
        Task<FieldResponse?> ComputeRectangularFrameAsync(RectangularFrameRequest request, CancellationToken cancellationToken = default);
        Task<FieldResponse?> ComputeRectangularFrameRibbonAsync(RectangularFrameRibbonRequest request, CancellationToken cancellationToken = default);
        Task<FieldResponse?> ComputeArchimedesSpiralAsync(ArchimedesSpiralFieldRequest request, CancellationToken cancellationToken = default);
        Task<FieldResponse?> ComputeHelmholtzRingsAsync(HelmholtzRingsFieldRequest request, CancellationToken cancellationToken = default);

    }
}

