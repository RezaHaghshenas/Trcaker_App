using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Tracking.Queries.GetLastLocation;

public sealed class GetLastLocationQueryHandler(
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetLastLocationQuery, TrackingLocationDto?>
{
    public async Task<TrackingLocationDto?> Handle(GetLastLocationQuery request, CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device is null)
        {
            return null;
        }

        var locationPoint = await locationPointRepository.GetLastByDeviceIdAsync(device.Id, cancellationToken);

        return locationPoint is null ? null : TrackingLocationDto.FromEntity(locationPoint);
    }
}
