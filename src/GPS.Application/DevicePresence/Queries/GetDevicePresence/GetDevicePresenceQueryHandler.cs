using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.DevicePresence.Queries.GetDevicePresence;

public sealed class GetDevicePresenceQueryHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<GetDevicePresenceQuery, DevicePresenceDto?>
{
    public async Task<DevicePresenceDto?> Handle(
        GetDevicePresenceQuery request,
        CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device is null)
        {
            return null;
        }

        return new DevicePresenceDto(
            device.DeviceIdentifier,
            DevicePresenceRules.IsOnline(device.LastSeenAt),
            device.LastSeenAt,
            DevicePresenceRules.OfflineAfterSeconds);
    }
}
