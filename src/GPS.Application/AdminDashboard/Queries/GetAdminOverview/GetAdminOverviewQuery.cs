using MediatR;

namespace GPS.Application.AdminDashboard.Queries.GetAdminOverview;

public sealed record GetAdminOverviewQuery : IRequest<AdminOverviewDto>;
