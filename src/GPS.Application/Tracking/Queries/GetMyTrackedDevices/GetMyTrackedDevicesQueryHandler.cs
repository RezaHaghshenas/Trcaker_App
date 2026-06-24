using GPS.Application.Abstractions.Persistence;
using GPS.Application.Authentication;
using MediatR;

namespace GPS.Application.Tracking.Queries.GetMyTrackedDevices;

public sealed class GetMyTrackedDevicesQueryHandler(
    SessionResolver sessionResolver,
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetMyTrackedDevicesQuery, IReadOnlyList<UserDeviceTrackingDto>>
{
    public async Task<IReadOnlyList<UserDeviceTrackingDto>> Handle(
        GetMyTrackedDevicesQuery request,
        CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);
        var devices = await deviceRepository.GetByUserAccountIdAsync(
            sessionUser.UserAccountId,
            cancellationToken);
        var deviceIds = devices.Select(device => device.Id).ToList();
        var locationPoints = await locationPointRepository.GetLastByDeviceIdsAsync(deviceIds, cancellationToken);
        var lastLocationByDeviceId = locationPoints.ToDictionary(point => point.DeviceId);

        return devices
            .Select(device =>
            {
                lastLocationByDeviceId.TryGetValue(device.Id, out var locationPoint);

                return new UserDeviceTrackingDto(
                    device.Id,
                    device.DeviceIdentifier,
                    device.Status,
                    TrackingRules.IsOnline(device.LastSeenAt),
                    device.LastSeenAt,
                    locationPoint is null ? null : TrackingLocationDto.FromEntity(locationPoint));
            })
            .ToList();
    }
}
