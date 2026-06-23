using MediatR;

namespace GPS.Application.Devices.Commands.UpdateDevice;

public sealed record UpdateDeviceCommand(
    Guid Id,
    string SimCardMobileNumber,
    string? Imei,
    string? FirmwareVersion) : IRequest<DeviceDto?>;
