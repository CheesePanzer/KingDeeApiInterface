using System.Text.Json;
using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.Materials;
using KingDeeApi.Services;

namespace KingDeeApi.Tests.Services;

public sealed class KingDeeMaterialServiceTests
{
    [Fact]
    public async Task BatchQueryAsync_UsesDocumentedPathAndModels()
    {
        var client = new StubErpClient(new MaterialBatchQueryResult());
        var service = new KingDeeMaterialService(client);
        var request = new MaterialBatchQueryRequest { PageSize = 10 };

        await service.BatchQueryAsync(request);

        Assert.Equal("v2/basedata/bd_material/batchQuery", client.RequestPath);
        Assert.Same(request, client.Request);
    }

    [Fact]
    public void BatchQueryRequest_SerializesIdAndNumberFilters()
    {
        var request = new MaterialBatchQueryRequest
        {
            PageSize = 10,
            Data = new MaterialBatchQueryFilter
            {
                Ids = ["1"],
                Numbers = ["MATERIAL-001"]
            }
        };

        var json = JsonSerializer.Serialize(request);

        Assert.Contains("\"id\":[\"1\"]", json, StringComparison.Ordinal);
        Assert.Contains("\"number\":[\"MATERIAL-001\"]", json, StringComparison.Ordinal);
    }

    [Fact]
    public async Task BatchDeleteAsync_UsesDocumentedPath()
    {
        var client = new StubErpClient(new MaterialBatchDeleteResult());
        var service = new KingDeeMaterialService(client);

        await service.BatchDeleteAsync(new MaterialBatchDeleteRequest
        {
            Data = new MaterialBatchDeleteData { Id = "1" }
        });

        Assert.Equal("v2/basedata/bd_material/batchDelete", client.RequestPath);
    }

    [Fact]
    public async Task BatchAddAllAsync_UsesDocumentedPath()
    {
        var client = new StubErpClient(JsonDocument.Parse("{}").RootElement.Clone());
        var service = new KingDeeMaterialService(client);

        await service.BatchAddAllAsync(new MaterialBatchAddAllRequest
        {
            Materials = []
        });

        Assert.Equal("v2/basedata/material/batchAddAll", client.RequestPath);
    }

    private sealed class StubErpClient : IKingDeeErpClient
    {
        private readonly object _response;

        public StubErpClient(object response)
        {
            _response = response;
        }

        public string? RequestPath { get; private set; }

        public object? Request { get; private set; }

        public Task<TResponse> PostAsync<TRequest, TResponse>(
            string requestPath,
            TRequest request,
            KingDeeRequestOptions? requestOptions = null,
            CancellationToken cancellationToken = default)
        {
            RequestPath = requestPath;
            Request = request;
            return Task.FromResult((TResponse)_response);
        }
    }
}
