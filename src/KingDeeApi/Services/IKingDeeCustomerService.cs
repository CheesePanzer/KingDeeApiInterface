using KingDeeApi.Http;
using KingDeeApi.Models.Customers;

namespace KingDeeApi.Services;

public interface IKingDeeCustomerService
{
    /// <summary>新增客户。</summary>
    Task<CustomerBatchOperationResult> AddAsync(
        CustomerAddRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>分页查询客户。</summary>
    Task<CustomerQueryResult> QueryAsync(
        CustomerQueryRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);

    /// <summary>批量删除客户。</summary>
    Task<CustomerBatchOperationResult> BatchDeleteAsync(
        CustomerBatchDeleteRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
