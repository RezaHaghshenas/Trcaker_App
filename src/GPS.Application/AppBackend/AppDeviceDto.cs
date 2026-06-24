using GPS.Application.Tracking;
using GPS.Domain.Enums;

namespace GPS.Application.AppBackend;

public sealed record AppDeviceDto(
    Guid DeviceId,
    string DeviceIdentifier,
    string SimCardMobileNumber,
    string? Imei,
    DeviceStatus Status,
    bool IsOnline,
    DateTimeOffset? LastSeenAt,
    TrackingLocationDto? LastLocation);
