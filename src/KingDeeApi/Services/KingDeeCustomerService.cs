using KingDeeApi.Clients;
using KingDeeApi.Http;
using KingDeeApi.Models.Customers;

namespace KingDeeApi.Services;

internal sealed class KingDeeCustomerService : IKingDeeCustomerService
{
    private const string AddPath = "v2/basedata/bd_customer/add";
    private const string QueryPath = "v2/basedata/bd_customer/query";
    private const string BatchDeletePath = "v2/basedata/bd_customer/batchDelete";

    private readonly IKingDeeErpClient _client;

    public KingDeeCustomerService(IKingDeeErpClient client)
    {
        _client = client;
    }

    public Task<CustomerBatchOperationResult> AddAsync(
        CustomerAddRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<CustomerAddRequest, CustomerBatchOperationResult>(
            AddPath,
            request,
            requestOptions,
            cancellationToken);

    public Task<CustomerQueryResult> QueryAsync(
        CustomerQueryRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<CustomerQueryRequest, CustomerQueryResult>(
            QueryPath,
            request,
            requestOptions,
            cancellationToken);

    public Task<CustomerBatchOperationResult> BatchDeleteAsync(
        CustomerBatchDeleteRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _client.PostAsync<CustomerBatchDeleteRequest, CustomerBatchOperationResult>(
            BatchDeletePath,
            request,
            requestOptions,
            cancellationToken);
}
