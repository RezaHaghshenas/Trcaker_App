using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Devices.Commands.ChangeDeviceStatus;

public sealed record ChangeDeviceStatusCommand(Guid Id, DeviceStatus Status) : IRequest<DeviceDto?>;
