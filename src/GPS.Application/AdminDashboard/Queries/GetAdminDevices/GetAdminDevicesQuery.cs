using MediatR;

namespace GPS.Application.AdminDashboard.Queries.GetAdminDevices;

public sealed record GetAdminDevicesQuery(
    int PageNumber = 1,
    int PageSize = 20) : IRequest<IReadOnlyList<AdminDeviceDto>>;
