using MediatR;

namespace GPS.Application.Tracking.Queries.GetLocationHistory;

public sealed record GetLocationHistoryQuery(
    string DeviceIdentifier,
    DateTimeOffset From,
    DateTimeOffset To) : IRequest<IReadOnlyList<TrackingLocationDto>?>;
