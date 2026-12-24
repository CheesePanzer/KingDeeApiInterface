using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.SalesOrders;

namespace KingDeeApi.Services;

internal sealed class KingDeeSalesOrderService : IKingDeeSalesOrderService
{
    private const string BatchAddPath = "v2/sm/sm_salorder/batchAdd";

    private readonly IKingDeeErpClient _client;

    public KingDeeSalesOrderService(IKingDeeErpClient client)
    {
        _client = client;
    }

    public Task<SalesOrderBatchOperationResult> BatchAddAsync(
        SalesOrderBatchAddRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<SalesOrderBatchAddRequest, SalesOrderBatchOperationResult>(
            BatchAddPath,
            request,
            requestOptions,
            cancellationToken);
}
