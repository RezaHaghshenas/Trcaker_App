using GPS.Domain.Enums;

namespace GPS.Application.Tracking;

public sealed record DeviceStatusDto(
    string DeviceIdentifier,
    DeviceStatus Status,
    bool IsOnline,
    DateTimeOffset? LastSeenAt,
    DateTimeOffset? LastRecordedAt,
    decimal? LastSpeedKph,
    int? LastSatellites);
