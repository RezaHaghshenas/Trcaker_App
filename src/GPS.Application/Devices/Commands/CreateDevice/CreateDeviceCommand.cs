using MediatR;

namespace GPS.Application.Devices.Commands.CreateDevice;

public sealed record CreateDeviceCommand(
    Guid UserAccountId,
    string DeviceIdentifier,
    string Password,
    string SimCardMobileNumber,
    string? Imei,
    string? FirmwareVersion) : IRequest<DeviceDto>;
