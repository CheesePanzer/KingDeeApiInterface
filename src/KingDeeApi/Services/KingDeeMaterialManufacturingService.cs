using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.MaterialManufacturing;

namespace KingDeeApi.Services;

internal sealed class KingDeeMaterialManufacturingService
    : IKingDeeMaterialManufacturingService
{
    private const string BatchQueryPath = "v2/sbd/bd_materialmftinfo/batchQuery";
    private const string BatchSavePath = "v2/sbd/bd_materialmftinfo/batchSave";
    private const string BatchUpdatePath = "v2/sbd/bd_materialmftinfo/batchUpdate";

    private readonly IKingDeeErpClient _client;

    public KingDeeMaterialManufacturingService(IKingDeeErpClient client)
    {
        _client = client;
    }

    public Task<MaterialManufacturingBatchQueryResult> BatchQueryAsync(
        MaterialManufacturingBatchQueryRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<
            MaterialManufacturingBatchQueryRequest,
            MaterialManufacturingBatchQueryResult>(
            BatchQueryPath,
            request,
            requestOptions,
            cancellationToken);

    public Task<MaterialManufacturingBatchOperationResult> BatchSaveAsync(
        MaterialManufacturingBatchSaveRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<
            MaterialManufacturingBatchSaveRequest,
            MaterialManufacturingBatchOperationResult>(
            BatchSavePath,
            request,
            requestOptions,
            cancellationToken);

    public Task<MaterialManufacturingBatchOperationResult> BatchUpdateAsync(
        MaterialManufacturingBatchUpdateRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<
            MaterialManufacturingBatchUpdateRequest,
            MaterialManufacturingBatchOperationResult>(
            BatchUpdatePath,
            request,
            requestOptions,
            cancellationToken);
}
