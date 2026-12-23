using KingDeeApi.Configuration;

namespace KingDeeApi.Tests.Configuration;

public sealed class KingDeeErpOptionsValidatorTests
{
    [Fact]
    public void Validate_ReturnsNormalizedRootDomain()
    {
        var options = CreateValidOptions();
        options.Domain = "https://example.kingdee.com";

        var domain = KingDeeErpOptionsValidator.Validate(options);

        Assert.Equal("https://example.kingdee.com/", domain.AbsoluteUri);
    }

    [Theory]
    [InlineData("https://example.kingdee.com/kapi")]
    [InlineData("https://example.kingdee.com/path")]
    [InlineData("not-a-uri")]
    public void Validate_RejectsInvalidDomain(string domain)
    {
        var options = CreateValidOptions();
        options.Domain = domain;

        Assert.Throws<ArgumentException>(() => KingDeeErpOptionsValidator.Validate(options));
    }

    [Fact]
    public void Options_DefaultToChinaStandardTime()
    {
        var options = new KingDeeErpOptions();

        Assert.Equal(TimeSpan.FromHours(8), options.TimestampTimeZone.BaseUtcOffset);
    }

    private static KingDeeErpOptions CreateValidOptions() => new()
    {
        Domain = "https://example.kingdee.com",
        Identity = "identity",
        AppId = "app-id",
        AppSecret = "app-secret",
        Username = "username",
        AccountId = "account-id"
    };
}
