using MediatR;

namespace GPS.Application.Devices.Queries.GetDevices;

public sealed record GetDevicesQuery(int PageNumber = 1, int PageSize = 20) : IRequest<IReadOnlyList<DeviceDto>>;
