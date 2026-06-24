using MediatR;

namespace GPS.Application.DevicePresence.Queries.GetDevicePresence;

public sealed record GetDevicePresenceQuery(string DeviceIdentifier) : IRequest<DevicePresenceDto?>;
