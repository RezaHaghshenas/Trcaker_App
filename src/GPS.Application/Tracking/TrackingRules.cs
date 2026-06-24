namespace GPS.Application.Tracking;

internal static class TrackingRules
{
    public static bool IsOnline(DateTimeOffset? lastSeenAt)
    {
        return lastSeenAt is not null
            && lastSeenAt.Value >= DateTimeOffset.UtcNow.AddMinutes(-2);
    }
}
