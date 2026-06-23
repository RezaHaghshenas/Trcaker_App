using GPS.Domain.Enums;

namespace GPS.Api.Endpoints;

public sealed record ChangeDeviceStatusRequest(DeviceStatus Status);
