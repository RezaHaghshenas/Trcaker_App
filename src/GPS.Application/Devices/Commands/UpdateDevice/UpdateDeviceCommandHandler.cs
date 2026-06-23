using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Devices.Commands.UpdateDevice;

public sealed class UpdateDeviceCommandHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<UpdateDeviceCommand, DeviceDto?>
{
    public async Task<DeviceDto?> Handle(UpdateDeviceCommand request, CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdAsync(request.Id, cancellationToken);

        if (device is null)
        {
            return null;
        }

        if (request.SimCardMobileNumber != device.SimCardMobileNumber
            && await deviceRepository.ExistsBySimCardMobileNumberAsync(request.SimCardMobileNumber, cancellationToken))
        {
            throw new InvalidOperationException("A device with this SIM card mobile number already exists.");
        }

        if (!string.IsNullOrWhiteSpace(request.Imei)
            && request.Imei != device.Imei
            && await deviceRepository.ExistsByImeiAsync(request.Imei, cancellationToken))
        {
            throw new InvalidOperationException("A device with this IMEI already exists.");
        }

        device.SimCardMobileNumber = request.SimCardMobileNumber.Trim();
        device.Imei = string.IsNullOrWhiteSpace(request.Imei) ? null : request.Imei.Trim();
        device.FirmwareVersion = string.IsNullOrWhiteSpace(request.FirmwareVersion) ? null : request.FirmwareVersion.Trim();

        await deviceRepository.UpdateAsync(device, cancellationToken);

        return DeviceDto.FromEntity(device);
    }
}
