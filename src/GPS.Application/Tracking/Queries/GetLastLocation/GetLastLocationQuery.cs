using MediatR;

namespace GPS.Application.Tracking.Queries.GetLastLocation;

public sealed record GetLastLocationQuery(string DeviceIdentifier) : IRequest<TrackingLocationDto?>;
