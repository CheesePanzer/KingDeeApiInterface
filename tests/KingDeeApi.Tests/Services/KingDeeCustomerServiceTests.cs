using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.Customers;
using KingDeeApi.Services;

namespace KingDeeApi.Tests.Services;

public sealed class KingDeeCustomerServiceTests
{
    [Theory]
    [InlineData("add", "v2/basedata/bd_customer/add")]
    [InlineData("query", "v2/basedata/bd_customer/query")]
    [InlineData("delete", "v2/basedata/bd_customer/batchDelete")]
    public async Task Operation_UsesDocumentedPath(string operation, string expectedPath)
    {
        var client = new StubErpClient();
        var service = new KingDeeCustomerService(client);

        switch (operation)
        {
            case "add":
                await service.AddAsync(new CustomerAddRequest { Data = [] });
                break;
            case "query":
                await service.QueryAsync(new CustomerQueryRequest { PageSize = 10 });
                break;
            case "delete":
                await service.BatchDeleteAsync(new CustomerBatchDeleteRequest
                {
                    Data = new CustomerBatchDeleteData { Ids = [] }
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
