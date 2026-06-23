using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.UserAccounts.Queries.GetUserAccounts;

public sealed class GetUserAccountsQueryHandler(
    IUserAccountRepository userAccountRepository) : IRequestHandler<GetUserAccountsQuery, IReadOnlyList<UserAccountDto>>
{
    public async Task<IReadOnlyList<UserAccountDto>> Handle(
        GetUserAccountsQuery request,
        CancellationToken cancellationToken)
    {
        var userAccounts = await userAccountRepository.GetListAsync(
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return userAccounts
            .Select(UserAccountDto.FromEntity)
            .ToList();
    }
}
