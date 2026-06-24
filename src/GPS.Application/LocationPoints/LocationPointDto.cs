using GPS.Domain.Entities;

namespace GPS.Application.LocationPoints;

public sealed record LocationPointDto(
    Guid Id,
    Guid DeviceId,
    string DeviceIdentifier,
    DateTimeOffset RecordedAt,
    DateTimeOffset ReceivedAt,
    decimal Latitude,
    decimal Longitude,
    decimal? SpeedKph,
    decimal? Heading,
    decimal? AltitudeMeters,
    int? Satellites)
{
    public static LocationPointDto FromEntity(LocationPoint locationPoint, string deviceIdentifier)
    {
        return new LocationPointDto(
            locationPoint.Id,
            locationPoint.DeviceId,
            deviceIdentifier,
            locationPoint.RecordedAt,
            locationPoint.ReceivedAt,
            locationPoint.Latitude,
            locationPoint.Longitude,
            locationPoint.SpeedKph,
            locationPoint.HeadingDegrees,
            locationPoint.AltitudeMeters,
            locationPoint.Satellites);
    }
}
