using System.Net.Http.Json;
using MagneticFieldSaaS.UI.Models;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.Extensions.Options;

namespace MagneticFieldSaaS.UI.Services
{
    public class FieldApiClient : IFieldApiClient
    {
        private readonly HttpClient _httpClient;

        public FieldApiClient(HttpClient httpClient, IOptions<ApiOptions> options)
        {
            _httpClient = httpClient;

            var baseUrl = options.Value.BaseUrl?.TrimEnd('/');
            if (!string.IsNullOrEmpty(baseUrl))
            {
                _httpClient.BaseAddress = new Uri(baseUrl);
            }
        }

        public async Task<FieldResponse?> ComputeHelixAsync(HelixFieldRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/field/helix", request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                // можно логировать/кидать исключение, но для UI вернём null
                return null;
            }

            return await response.Content.ReadFromJsonAsync<FieldResponse>(cancellationToken: cancellationToken);
        }

        public async Task<FieldResponse?> ComputeDoubleCylinderAsync(DoubleCylinderRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/field/double-cylinder", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FieldResponse>(cancellationToken: cancellationToken);
        }

        public async Task<FieldResponse?> ComputeRectangularFrameAsync(RectangularFrameRequest request, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/field/rectangular-frame", request, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FieldResponse>(cancellationToken: cancellationToken);
        }

        public async Task<FieldResponse?> ComputeRectangularFrameRibbonAsync(
            RectangularFrameRibbonRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/api/field/rectangular-frame-ribbon", request, cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FieldResponse>(cancellationToken: cancellationToken);
        }

        public async Task<FieldResponse?> ComputeArchimedesSpiralAsync(
            ArchimedesSpiralFieldRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/field/archimedes-spiral", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FieldResponse>(cancellationToken: cancellationToken);
        }

        public async Task<FieldResponse?> ComputeHelmholtzRingsAsync(
            HelmholtzRingsFieldRequest request,
            CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/field/helmholtz-rings", request, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<FieldResponse>(cancellationToken: cancellationToken);
        }

    }
}

