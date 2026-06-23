using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Entities;
using MediatR;

namespace GPS.Application.Devices.Commands.CreateDevice;

public sealed class CreateDeviceCommandHandler(
    IDeviceRepository deviceRepository,
    IUserAccountRepository userAccountRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<CreateDeviceCommand, DeviceDto>
{
    public async Task<DeviceDto> Handle(CreateDeviceCommand request, CancellationToken cancellationToken)
    {
        var userAccount = await userAccountRepository.GetByIdAsync(request.UserAccountId, cancellationToken);

        if (userAccount is null)
        {
            throw new InvalidOperationException("User account was not found.");
        }

        if (await deviceRepository.ExistsByDeviceIdentifierAsync(request.DeviceIdentifier, cancellationToken))
        {
            throw new InvalidOperationException("A device with this identifier already exists.");
        }

        if (await deviceRepository.ExistsBySimCardMobileNumberAsync(request.SimCardMobileNumber, cancellationToken))
        {
            throw new InvalidOperationException("A device with this SIM card mobile number already exists.");
        }

        if (!string.IsNullOrWhiteSpace(request.Imei)
            && await deviceRepository.ExistsByImeiAsync(request.Imei, cancellationToken))
        {
            throw new InvalidOperationException("A device with this IMEI already exists.");
        }

        var device = new Device
        {
            UserAccountId = request.UserAccountId,
            DeviceIdentifier = request.DeviceIdentifier.Trim(),
            PasswordHash = passwordHasher.Hash(request.Password),
            SimCardMobileNumber = request.SimCardMobileNumber.Trim(),
            Imei = string.IsNullOrWhiteSpace(request.Imei) ? null : request.Imei.Trim(),
            FirmwareVersion = string.IsNullOrWhiteSpace(request.FirmwareVersion) ? null : request.FirmwareVersion.Trim()
        };

        await deviceRepository.AddAsync(device, cancellationToken);

        return DeviceDto.FromEntity(device);
    }
}
