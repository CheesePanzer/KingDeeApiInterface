using System.Text.Json;
using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.Materials;

namespace KingDeeApi.Services;

internal sealed class KingDeeMaterialService : IKingDeeMaterialService
{
    private const string BatchAddAllPath = "v2/basedata/material/batchAddAll";
    private const string BatchQueryPath = "v2/basedata/bd_material/batchQuery";
    private const string BatchDeletePath = "v2/basedata/bd_material/batchDelete";

    private readonly IKingDeeErpClient _client;

    public KingDeeMaterialService(IKingDeeErpClient client)
    {
        _client = client;
    }

    public Task<JsonElement> BatchAddAllAsync(
        MaterialBatchAddAllRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<MaterialBatchAddAllRequest, JsonElement>(
            BatchAddAllPath,
            request,
            requestOptions,
            cancellationToken);

    public Task<MaterialBatchQueryResult> BatchQueryAsync(
        MaterialBatchQueryRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<MaterialBatchQueryRequest, MaterialBatchQueryResult>(
            BatchQueryPath,
            request,
            requestOptions,
            cancellationToken);

    public Task<MaterialBatchDeleteResult> BatchDeleteAsync(
        MaterialBatchDeleteRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<MaterialBatchDeleteRequest, MaterialBatchDeleteResult>(
            BatchDeletePath,
            request,
            requestOptions,
            cancellationToken);
}
