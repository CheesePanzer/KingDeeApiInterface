using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.Boms;
using KingDeeApi.Services;

namespace KingDeeApi.Tests.Services;

public sealed class KingDeeBomServiceTests
{
    [Fact]
    public async Task BatchAddAsync_UsesDocumentedPath()
    {
        var client = new StubErpClient();
        var service = new KingDeeBomService(client);

        await service.BatchAddAsync(new BomBatchAddRequest { Data = [] });

        Assert.Equal("v2/fmm/pdm_mftbom/batchAdd", client.RequestPath);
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
            return Task.FromResult((TResponse)(object)new BomBatchOperationResult());
        }
    }
}
