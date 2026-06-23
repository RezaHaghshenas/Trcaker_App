using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Devices.Queries.GetDeviceById;

public sealed class GetDeviceByIdQueryHandler(
    IDeviceRepository deviceRepository) : IRequestHandler<GetDeviceByIdQuery, DeviceDto?>
{
    public async Task<DeviceDto?> Handle(GetDeviceByIdQuery request, CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdAsync(request.Id, cancellationToken);

        return device is null ? null : DeviceDto.FromEntity(device);
    }
}
