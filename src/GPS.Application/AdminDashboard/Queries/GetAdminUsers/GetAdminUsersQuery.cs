using MediatR;

namespace GPS.Application.AdminDashboard.Queries.GetAdminUsers;

public sealed record GetAdminUsersQuery(
    int PageNumber = 1,
    int PageSize = 20) : IRequest<IReadOnlyList<AdminUserDto>>;
