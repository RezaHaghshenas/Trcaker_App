using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Devices.Commands.ChangeDeviceStatus;

public sealed class ChangeDeviceStatusCommandHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<ChangeDeviceStatusCommand, DeviceDto?>
{
    public async Task<DeviceDto?> Handle(
        ChangeDeviceStatusCommand request,
        CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdAsync(request.Id, cancellationToken);

        if (device is null)
        {
            return null;
        }

        device.Status = request.Status;

        if (request.Status == DeviceStatus.Active && device.ActivatedAt is null)
        {
            device.ActivatedAt = DateTimeOffset.UtcNow;
        }

        await deviceRepository.UpdateAsync(device, cancellationToken);

        return DeviceDto.FromEntity(device);
    }
}
