using MediatR;

namespace GPS.Application.Devices.Queries.GetDeviceById;

public sealed record GetDeviceByIdQuery(Guid Id) : IRequest<DeviceDto?>;
