using GPS.Domain.Entities;

namespace GPS.Application.Tracking;

public sealed record TrackingLocationDto(
    DateTimeOffset RecordedAt,
    DateTimeOffset ReceivedAt,
    decimal Latitude,
    decimal Longitude,
    decimal? SpeedKph,
    decimal? Heading,
    decimal? AltitudeMeters,
    int? Satellites)
{
    public static TrackingLocationDto FromEntity(LocationPoint locationPoint)
    {
        return new TrackingLocationDto(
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
