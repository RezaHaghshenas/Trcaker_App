using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.AdminDashboard.Queries.GetAdminDevices;

public sealed class GetAdminDevicesQueryHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<GetAdminDevicesQuery, IReadOnlyList<AdminDeviceDto>>
{
    public async Task<IReadOnlyList<AdminDeviceDto>> Handle(
        GetAdminDevicesQuery request,
        CancellationToken cancellationToken)
    {
        var devices = await deviceRepository.GetListWithUserAccountAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return devices
            .Select(device => AdminDeviceDto.FromEntity(
                device,
                AdminDashboardRules.IsOnline(device.LastSeenAt)))
            .ToList();
    }
}
