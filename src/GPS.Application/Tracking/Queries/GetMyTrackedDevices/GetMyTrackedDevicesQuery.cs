using MediatR;

namespace GPS.Application.Tracking.Queries.GetMyTrackedDevices;

public sealed record GetMyTrackedDevicesQuery(string SessionToken) : IRequest<IReadOnlyList<UserDeviceTrackingDto>>;
