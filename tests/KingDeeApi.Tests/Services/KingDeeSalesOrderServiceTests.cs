using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.SalesOrders;
using KingDeeApi.Services;

namespace KingDeeApi.Tests.Services;

public sealed class KingDeeSalesOrderServiceTests
{
    [Fact]
    public async Task BatchAddAsync_UsesDocumentedPath()
    {
        var client = new StubErpClient();
        var service = new KingDeeSalesOrderService(client);

        await service.BatchAddAsync(new SalesOrderBatchAddRequest { Data = [] });

        Assert.Equal("v2/sm/sm_salorder/batchAdd", client.RequestPath);
    }

    private sealed class StubErpClient : IKingDeeErpClient
    {
        public string? RequestPath { get; private set; }

        public Task<TResponse> PostAsync<TRequest, TResponse>(
            string requestPath,
            TRequest request,
            KingDeeRequestOptions? requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            RequestPath = requestPath;
            return Task.FromResult((TResponse)(object)new SalesOrderBatchOperationResult());
        }
    }
}
