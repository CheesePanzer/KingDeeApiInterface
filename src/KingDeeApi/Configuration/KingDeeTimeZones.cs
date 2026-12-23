namespace KingDeeApi.Configuration;

public static class KingDeeTimeZones
{
    public static TimeZoneInfo ChinaStandard { get; } = TimeZoneInfo.CreateCustomTimeZone(
        "KingDeeApi.UTC+08:00",
        TimeSpan.FromHours(8),
        "China Standard Time (UTC+08:00)",
        "China Standard Time (UTC+08:00)");
}
