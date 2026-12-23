using KingDeeApi.Authentication;

namespace KingDeeApi.Tests.Authentication;

public sealed class InMemoryKingDeeTokenStoreTests
{
    [Fact]
    public async Task AddOrUpdateTokenAsync_ReplacesCurrentToken()
    {
        var store = new InMemoryKingDeeTokenStore();
        var first = new KingDeeAccessToken("first", DateTimeOffset.UtcNow.AddHours(1));
        var second = new KingDeeAccessToken("second", DateTimeOffset.UtcNow.AddHours(2));

        await store.AddOrUpdateTokenAsync(first);
        await store.AddOrUpdateTokenAsync(second);

        Assert.Same(second, await store.GetTokenAsync());
    }

    [Fact]
    public void Token_ToString_DoesNotExposeValue()
    {
        var token = new KingDeeAccessToken("sensitive-token", DateTimeOffset.UtcNow);

        Assert.DoesNotContain("sensitive-token", token.ToString(), StringComparison.Ordinal);
    }
}
