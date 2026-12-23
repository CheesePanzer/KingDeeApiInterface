namespace KingDeeApi.Authentication;

public interface IKingDeeTokenStore
{
    ValueTask<KingDeeAccessToken?> GetTokenAsync(
        CancellationToken cancellationToken = default);

    ValueTask AddOrUpdateTokenAsync(
        KingDeeAccessToken token,
        CancellationToken cancellationToken = default);
}
