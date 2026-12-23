using KingDeeApi.Http;

namespace KingDeeApi.Clients;

public interface IKingDeeErpClient
{
    Task<TResponse> PostAsync<TRequest, TResponse>(
        string requestPath,
        TRequest request,
        KingDeeRequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default);
}
