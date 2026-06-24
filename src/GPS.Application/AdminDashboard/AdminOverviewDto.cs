namespace GPS.Application.AdminDashboard;

public sealed record AdminOverviewDto(
    int TotalUsers,
    int ActiveUsers,
    int TotalDevices,
    int OnlineDevices,
    int OfflineDevices,
    int LocationPointsToday,
    int OfflineAfterSeconds);
