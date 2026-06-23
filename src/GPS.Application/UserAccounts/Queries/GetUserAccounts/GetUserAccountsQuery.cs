using MediatR;

namespace GPS.Application.UserAccounts.Queries.GetUserAccounts;

public sealed record GetUserAccountsQuery(int PageNumber = 1, int PageSize = 20) : IRequest<IReadOnlyList<UserAccountDto>>;
