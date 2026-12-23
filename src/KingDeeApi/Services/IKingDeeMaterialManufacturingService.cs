using KingDeeApi.Http;
using KingDeeApi.Models.MaterialManufacturing;

namespace KingDeeApi.Services;

public interface IKingDeeMaterialManufacturingService
{
    /// <summary>分页批量查询物料生产信息。</summary>
    Task<MaterialManufacturingBatchQueryResult> BatchQueryAsync(
        MaterialManufacturingBatchQueryRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>批量新增物料生产信息。</summary>
    Task<MaterialManufacturingBatchOperationResult> BatchSaveAsync(
        MaterialManufacturingBatchSaveRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>批量更新物料生产信息。</summary>
    Task<MaterialManufacturingBatchOperationResult> BatchUpdateAsync(
        MaterialManufacturingBatchUpdateRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
