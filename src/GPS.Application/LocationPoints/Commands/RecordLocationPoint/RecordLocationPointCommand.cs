using MediatR;

namespace GPS.Application.LocationPoints.Commands.RecordLocationPoint;

public sealed record RecordLocationPointCommand(
    string DeviceIdentifier,
    DateTimeOffset RecordedAt,
    decimal Latitude,
    decimal Longitude,
    decimal? SpeedKph,
    decimal? Heading,
    decimal? AltitudeMeters,
    int? Satellites) : IRequest<LocationPointDto?>;
