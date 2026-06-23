using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Devices.Queries.GetDevicesByUserAccount;

public sealed class GetDevicesByUserAccountQueryHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<GetDevicesByUserAccountQuery, IReadOnlyList<DeviceDto>>
{
    public async Task<IReadOnlyList<DeviceDto>> Handle(
        GetDevicesByUserAccountQuery request,
        CancellationToken cancellationToken)
    {
        var devices = await deviceRepository.GetByUserAccountIdAsync(
            request.UserAccountId,
            cancellationToken);

        return devices.Select(DeviceDto.FromEntity).ToList();
    }
}
