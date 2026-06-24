using GPS.Domain.Enums;

namespace GPS.Application.Tracking;

public sealed record UserDeviceTrackingDto(
    Guid DeviceId,
    string DeviceIdentifier,
    DeviceStatus Status,
    bool IsOnline,
    DateTimeOffset? LastSeenAt,
    TrackingLocationDto? LastLocation);
