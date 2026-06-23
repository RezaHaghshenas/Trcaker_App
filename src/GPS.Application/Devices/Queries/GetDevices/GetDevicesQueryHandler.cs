using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Devices.Queries.GetDevices;

public sealed class GetDevicesQueryHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<GetDevicesQuery, IReadOnlyList<DeviceDto>>
{
    public async Task<IReadOnlyList<DeviceDto>> Handle(
        GetDevicesQuery request,
        CancellationToken cancellationToken)
    {
        var devices = await deviceRepository.GetListAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return devices.Select(DeviceDto.FromEntity).ToList();
    }
}
