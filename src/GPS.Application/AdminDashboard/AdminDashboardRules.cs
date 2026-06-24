namespace GPS.Application.AdminDashboard;

internal static class AdminDashboardRules
{
    public const int OfflineAfterSeconds = 120;

    public static DateTimeOffset OnlineSince()
    {
        return DateTimeOffset.UtcNow.AddSeconds(-OfflineAfterSeconds);
    }

    public static bool IsOnline(DateTimeOffset? lastSeenAt)
    {
        return lastSeenAt is not null && lastSeenAt.Value >= OnlineSince();
    }
}
