using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.AdminDashboard.Queries.GetAdminUsers;

public sealed class GetAdminUsersQueryHandler(
    IUserAccountRepository userAccountRepository) : IRequestHandler<GetAdminUsersQuery, IReadOnlyList<AdminUserDto>>
{
    public async Task<IReadOnlyList<AdminUserDto>> Handle(
        GetAdminUsersQuery request,
        CancellationToken cancellationToken)
    {
        var users = await userAccountRepository.GetListAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return users.Select(AdminUserDto.FromEntity).ToList();
    }
}
