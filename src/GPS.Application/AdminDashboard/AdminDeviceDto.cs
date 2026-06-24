using GPS.Domain.Entities;
using GPS.Domain.Enums;

namespace GPS.Application.AdminDashboard;

public sealed record AdminDeviceDto(
    Guid Id,
    Guid UserAccountId,
    string OwnerFullName,
    string OwnerMobileNumber,
    string DeviceIdentifier,
    string SimCardMobileNumber,
    string? Imei,
    DeviceStatus Status,
    bool IsOnline,
    DateTimeOffset? LastSeenAt,
    DateTimeOffset CreatedAt)
{
    public static AdminDeviceDto FromEntity(Device device, bool isOnline)
    {
        return new AdminDeviceDto(
            device.Id,
            device.UserAccountId,
            device.UserAccount?.FullName ?? string.Empty,
            device.UserAccount?.MobileNumber ?? string.Empty,
            device.DeviceIdentifier,
            device.SimCardMobileNumber,
            device.Imei,
            device.Status,
            isOnline,
            device.LastSeenAt,
            device.CreatedAt);
    }
}
