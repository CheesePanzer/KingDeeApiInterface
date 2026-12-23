namespace KingDeeApi.Configuration;

public sealed class KingDeeErpOptions
{
    public string Domain { get; set; } = string.Empty;

    public string Identity { get; set; } = string.Empty;

    public string AppId { get; set; } = string.Empty;

    public string AppSecret { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string AccountId { get; set; } = string.Empty;

    public string? Language { get; set; }

    public TimeZoneInfo TimestampTimeZone { get; set; } = KingDeeTimeZones.ChinaStandard;
}
