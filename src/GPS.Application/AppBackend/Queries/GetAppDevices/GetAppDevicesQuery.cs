using MediatR;

namespace GPS.Application.AppBackend.Queries.GetAppDevices;

public sealed record GetAppDevicesQuery(string SessionToken) : IRequest<IReadOnlyList<AppDeviceDto>>;
