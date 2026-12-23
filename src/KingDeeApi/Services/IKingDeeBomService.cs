using KingDeeApi.Http;
using KingDeeApi.Models.Boms;

namespace KingDeeApi.Services;

public interface IKingDeeBomService
{
    /// <summary>批量新增 BOM。</summary>
    Task<BomBatchOperationResult> BatchAddAsync(
        BomBatchAddRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
