using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.Boms;

namespace KingDeeApi.Services;

internal sealed class KingDeeBomService : IKingDeeBomService
{
    private const string BatchAddPath = "v2/fmm/pdm_mftbom/batchAdd";

    private readonly IKingDeeErpClient _client;

    public KingDeeBomService(IKingDeeErpClient client)
    {
        _client = client;
    }

    public Task<BomBatchOperationResult> BatchAddAsync(
        BomBatchAddRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<BomBatchAddRequest, BomBatchOperationResult>(
            BatchAddPath,
            request,
            requestOptions,
            cancellationToken);
}
