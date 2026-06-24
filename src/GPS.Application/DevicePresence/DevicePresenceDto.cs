namespace GPS.Application.DevicePresence;

public sealed record DevicePresenceDto(
    string DeviceIdentifier,
    bool IsOnline,
    DateTimeOffset? LastSeenAt,
    int OfflineAfterSeconds);
