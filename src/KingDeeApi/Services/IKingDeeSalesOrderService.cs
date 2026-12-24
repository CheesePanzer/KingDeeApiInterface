using KingDeeApi.Http;
using KingDeeApi.Models.SalesOrders;

namespace KingDeeApi.Services;

public interface IKingDeeSalesOrderService
{
    /// <summary>批量新增销售订单。</summary>
    Task<SalesOrderBatchOperationResult> BatchAddAsync(
        SalesOrderBatchAddRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
