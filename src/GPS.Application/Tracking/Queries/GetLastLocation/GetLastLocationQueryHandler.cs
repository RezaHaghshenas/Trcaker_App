using GPS.Application.Abstractions.Caching;
using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Tracking.Queries.GetLastLocation;

public sealed class GetLastLocationQueryHandler(
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository,
    ICacheService cacheService) : IRequestHandler<GetLastLocationQuery, TrackingLocationDto?>
{
    public async Task<TrackingLocationDto?> Handle(GetLastLocationQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"device:last-location:{request.DeviceIdentifier}";
        var cachedLocation = await cacheService.GetAsync<GPS.Application.LocationPoints.LocationPointDto>(cacheKey, cancellationToken);
        if (cachedLocation is not null)
        {
            return new TrackingLocationDto(
                cachedLocation.RecordedAt,
                cachedLocation.ReceivedAt,
                cachedLocation.Latitude,
                cachedLocation.Longitude,
                cachedLocation.SpeedKph,
                cachedLocation.Heading,
                cachedLocation.AltitudeMeters,
                cachedLocation.Satellites);
        }

        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device is null)
        {
            return null;
        }

        var locationPoint = await locationPointRepository.GetLastByDeviceIdAsync(device.Id, cancellationToken);
        if (locationPoint is null)
        {
            return null;
        }

        var dto = TrackingLocationDto.FromEntity(locationPoint);

        var cacheDto = GPS.Application.LocationPoints.LocationPointDto.FromEntity(locationPoint, device.DeviceIdentifier);
        await cacheService.SetAsync(cacheKey, cacheDto, TimeSpan.FromDays(7), cancellationToken);

        return dto;
    }
}
