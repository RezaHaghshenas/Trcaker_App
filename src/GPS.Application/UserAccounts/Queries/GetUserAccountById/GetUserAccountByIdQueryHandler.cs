using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.UserAccounts.Queries.GetUserAccountById;

public sealed class GetUserAccountByIdQueryHandler(
    IUserAccountRepository userAccountRepository) : IRequestHandler<GetUserAccountByIdQuery, UserAccountDto?>
{
    public async Task<UserAccountDto?> Handle(
        GetUserAccountByIdQuery request,
        CancellationToken cancellationToken)
    {
        var userAccount = await userAccountRepository.GetByIdAsync(request.Id, cancellationToken);

        return userAccount is null ? null : UserAccountDto.FromEntity(userAccount);
    }
}
