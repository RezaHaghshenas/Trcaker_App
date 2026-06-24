using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Tracking.Queries.GetDeviceTrackingStatus;

public sealed class GetDeviceTrackingStatusQueryHandler(
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetDeviceTrackingStatusQuery, DeviceStatusDto?>
{
    public async Task<DeviceStatusDto?> Handle(
        GetDeviceTrackingStatusQuery request,
        CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device is null)
        {
            return null;
        }

        var locationPoint = await locationPointRepository.GetLastByDeviceIdAsync(device.Id, cancellationToken);

        return new DeviceStatusDto(
            device.DeviceIdentifier,
            device.Status,
            TrackingRules.IsOnline(device.LastSeenAt),
            device.LastSeenAt,
            locationPoint?.RecordedAt,
            locationPoint?.SpeedKph,
            locationPoint?.Satellites);
    }
}
