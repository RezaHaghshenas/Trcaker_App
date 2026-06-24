using GPS.Application.Abstractions.Persistence;
using GPS.Application.Authentication;
using GPS.Application.Tracking;
using MediatR;

namespace GPS.Application.AppBackend.Queries.GetAppHome;

public sealed class GetAppHomeQueryHandler(
    SessionResolver sessionResolver,
    IUserAccountRepository userAccountRepository,
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetAppHomeQuery, AppHomeDto>
{
    public async Task<AppHomeDto> Handle(GetAppHomeQuery request, CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);
        var userAccount = await userAccountRepository.GetByIdAsync(sessionUser.UserAccountId, cancellationToken);

        if (userAccount is null || !userAccount.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired session.");
        }

        var devices = await deviceRepository.GetByUserAccountIdAsync(userAccount.Id, cancellationToken);
        var deviceIds = devices.Select(device => device.Id).ToList();
        var lastLocations = await locationPointRepository.GetLastByDeviceIdsAsync(deviceIds, cancellationToken);
        var lastLocationByDeviceId = lastLocations.ToDictionary(location => location.DeviceId);
        var profile = new AppProfileDto(
            userAccount.Id,
            userAccount.FullName,
            userAccount.MobileNumber,
            userAccount.Email,
            userAccount.IsActive);
        var appDevices = devices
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

        return new AppHomeDto(profile, appDevices);
    }
}
