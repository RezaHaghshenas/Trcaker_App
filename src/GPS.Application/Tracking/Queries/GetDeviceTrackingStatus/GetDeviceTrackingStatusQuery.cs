using MediatR;

namespace GPS.Application.Tracking.Queries.GetDeviceTrackingStatus;

public sealed record GetDeviceTrackingStatusQuery(string DeviceIdentifier) : IRequest<DeviceStatusDto?>;
