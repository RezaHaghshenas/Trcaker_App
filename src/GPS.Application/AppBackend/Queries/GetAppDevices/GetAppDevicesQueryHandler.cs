using GPS.Application.Abstractions.Persistence;
using GPS.Application.Authentication;
using GPS.Application.Tracking;
using MediatR;

namespace GPS.Application.AppBackend.Queries.GetAppDevices;

public sealed class GetAppDevicesQueryHandler(
    SessionResolver sessionResolver,
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetAppDevicesQuery, IReadOnlyList<AppDeviceDto>>
{
    public async Task<IReadOnlyList<AppDeviceDto>> Handle(
        GetAppDevicesQuery request,
        CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);
        var devices = await deviceRepository.GetByUserAccountIdAsync(
            sessionUser.UserAccountId,
            cancellationToken);
        var deviceIds = devices.Select(device => device.Id).ToList();
        var lastLocations = await locationPointRepository.GetLastByDeviceIdsAsync(deviceIds, cancellationToken);
        var lastLocationByDeviceId = lastLocations.ToDictionary(location => location.DeviceId);

        return devices
            .Select(device =>
            {
                lastLocationByDeviceId.TryGetValue(device.Id, out var lastLocation);

                return new AppDeviceDto(
                    device.Id,
                    device.DeviceIdentifier,
                    device.SimCardMobileNumber,
                    device.Imei,
                    device.Status,
                    AppPresenceRules.IsOnline(device.LastSeenAt),
                    device.LastSeenAt,
                    lastLocation is null ? null : TrackingLocationDto.FromEntity(lastLocation));
            })
            .ToList();
    }
}
