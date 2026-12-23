using System.Text.Json;
using KingDeeApi.Http;
using KingDeeApi.Models.Materials;

namespace KingDeeApi.Services;

public interface IKingDeeMaterialService
{
    /// <summary>批量新增物料及其组织公共信息。</summary>
    Task<JsonElement> BatchAddAllAsync(
        MaterialBatchAddAllRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    Task<MaterialBatchQueryResult> BatchQueryAsync(
        MaterialBatchQueryRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    Task<MaterialBatchDeleteResult> BatchDeleteAsync(
        MaterialBatchDeleteRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
    /// <summary>分页批量查询物料。</summary>
    /// <summary>按物料 ID 批量删除物料。</summary>
