using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.MaterialManufacturing;
using KingDeeApi.Services;

namespace KingDeeApi.Tests.Services;

public sealed class KingDeeMaterialManufacturingServiceTests
{
    [Theory]
    [InlineData("query", "v2/sbd/bd_materialmftinfo/batchQuery")]
    [InlineData("save", "v2/sbd/bd_materialmftinfo/batchSave")]
    [InlineData("update", "v2/sbd/bd_materialmftinfo/batchUpdate")]
    public async Task Operation_UsesDocumentedPath(string operation, string expectedPath)
    {
        var client = new StubErpClient();
        var service = new KingDeeMaterialManufacturingService(client);

        switch (operation)
        {
            case "query":
                await service.BatchQueryAsync(new MaterialManufacturingBatchQueryRequest
                {
                    PageSize = 10
                });
                break;
            case "save":
                await service.BatchSaveAsync(new MaterialManufacturingBatchSaveRequest
                {
                    Data = []
                });
                break;
            case "update":
                await service.BatchUpdateAsync(new MaterialManufacturingBatchUpdateRequest
                {
                    Data = []
                });
                break;
        }

        Assert.Equal(expectedPath, client.RequestPath);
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
            return Task.FromResult((TResponse)Activator.CreateInstance(typeof(TResponse))!);
        }
    }
}
