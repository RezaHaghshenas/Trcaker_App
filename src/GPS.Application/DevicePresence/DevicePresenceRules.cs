namespace GPS.Application.DevicePresence;

internal static class DevicePresenceRules
{
    public const int OfflineAfterSeconds = 120;

    public static bool IsOnline(DateTimeOffset? lastSeenAt)
    {
        return lastSeenAt is not null
            && lastSeenAt.Value >= DateTimeOffset.UtcNow.AddSeconds(-OfflineAfterSeconds);
    }
}
