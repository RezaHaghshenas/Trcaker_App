using MediatR;

namespace GPS.Application.UserAccounts.Queries.GetUserAccountById;

public sealed record GetUserAccountByIdQuery(Guid Id) : IRequest<UserAccountDto?>;
