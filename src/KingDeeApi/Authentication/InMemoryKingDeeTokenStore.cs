namespace KingDeeApi.Authentication;

internal sealed class InMemoryKingDeeTokenStore : IKingDeeTokenStore
{
    private KingDeeAccessToken? _token;

    public ValueTask<KingDeeAccessToken?> GetTokenAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return new ValueTask<KingDeeAccessToken?>(Volatile.Read(ref _token));
    }

    public ValueTask AddOrUpdateTokenAsync(
        KingDeeAccessToken token,
        CancellationToken cancellationToken = default)
    {
        if (token is null)
        {
            throw new ArgumentNullException(nameof(token));
        }

        cancellationToken.ThrowIfCancellationRequested();
        Interlocked.Exchange(ref _token, token);
        return default;
    }
}
