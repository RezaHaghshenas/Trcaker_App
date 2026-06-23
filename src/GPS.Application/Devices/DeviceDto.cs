using GPS.Domain.Entities;
using GPS.Domain.Enums;

namespace GPS.Application.Devices;

public sealed record DeviceDto(
    Guid Id,
    Guid UserAccountId,
    string DeviceIdentifier,
    string SimCardMobileNumber,
    string? Imei,
    string? FirmwareVersion,
    DeviceStatus Status,
    DateTimeOffset? ActivatedAt,
    DateTimeOffset? LastSeenAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt)
{
    public static DeviceDto FromEntity(Device device)
    {
        return new DeviceDto(
            device.Id,
            device.UserAccountId,
            device.DeviceIdentifier,
            device.SimCardMobileNumber,
            device.Imei,
            device.FirmwareVersion,
            device.Status,
            device.ActivatedAt,
            device.LastSeenAt,
            device.CreatedAt,
            device.UpdatedAt);
    }
}
