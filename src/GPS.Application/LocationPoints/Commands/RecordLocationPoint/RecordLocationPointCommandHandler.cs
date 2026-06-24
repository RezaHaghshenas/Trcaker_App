using GPS.Application.Abstractions.Caching;
using GPS.Application.Abstractions.Notifications;
using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using MediatR;

namespace GPS.Application.LocationPoints.Commands.RecordLocationPoint;

public sealed class RecordLocationPointCommandHandler(
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository,
    ICacheService cacheService,
    ISignalRNotificationService signalRNotificationService) : IRequestHandler<RecordLocationPointCommand, LocationPointDto?>
{
    public async Task<LocationPointDto?> Handle(
        RecordLocationPointCommand request,
        CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device is null)
        {
            return null;
        }

        var receivedAt = DateTimeOffset.UtcNow;
        var locationPoint = new LocationPoint
        {
            DeviceId = device.Id,
            RecordedAt = request.RecordedAt,
            ReceivedAt = receivedAt,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKph = request.SpeedKph,
            HeadingDegrees = request.Heading,
            AltitudeMeters = request.AltitudeMeters,
            Satellites = request.Satellites
        };

        await locationPointRepository.AddAsync(locationPoint, cancellationToken);

        device.LastSeenAt = receivedAt;
        await deviceRepository.UpdateAsync(device, cancellationToken);

        var dto = LocationPointDto.FromEntity(locationPoint, device.DeviceIdentifier);

        var cacheKey = $"device:last-location:{device.DeviceIdentifier}";
        await cacheService.SetAsync(cacheKey, dto, TimeSpan.FromDays(7), cancellationToken);

        await signalRNotificationService.NotifyLocationRecordedAsync(device.UserAccountId, device.DeviceIdentifier, dto, cancellationToken);

        return dto;
    }
}
