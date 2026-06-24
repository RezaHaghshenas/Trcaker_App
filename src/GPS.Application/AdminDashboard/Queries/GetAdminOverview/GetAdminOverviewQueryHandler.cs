using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.AdminDashboard.Queries.GetAdminOverview;

public sealed class GetAdminOverviewQueryHandler(
    IUserAccountRepository userAccountRepository,
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetAdminOverviewQuery, AdminOverviewDto>
{
    public async Task<AdminOverviewDto> Handle(GetAdminOverviewQuery request, CancellationToken cancellationToken)
    {
        var totalUsers = await userAccountRepository.CountAsync(cancellationToken);
        var activeUsers = await userAccountRepository.CountActiveAsync(cancellationToken);
        var totalDevices = await deviceRepository.CountAsync(cancellationToken);
        var onlineDevices = await deviceRepository.CountOnlineAsync(
            AdminDashboardRules.OnlineSince(),
            cancellationToken);
        var locationPointsToday = await locationPointRepository.CountSinceAsync(
            DateTimeOffset.UtcNow.Date,
            cancellationToken);

        return new AdminOverviewDto(
            totalUsers,
            activeUsers,
            totalDevices,
            onlineDevices,
            totalDevices - onlineDevices,
            locationPointsToday,
            AdminDashboardRules.OfflineAfterSeconds);
    }
}
