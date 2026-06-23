using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.UserAccounts.Commands.DeactivateUserAccount;

public sealed class DeactivateUserAccountCommandHandler(
    IUserAccountRepository userAccountRepository) : IRequestHandler<DeactivateUserAccountCommand, bool>
{
    public async Task<bool> Handle(
        DeactivateUserAccountCommand request,
        CancellationToken cancellationToken)
    {
        var userAccount = await userAccountRepository.GetByIdAsync(request.Id, cancellationToken);

        if (userAccount is null)
        {
            return false;
        }

        userAccount.IsActive = false;

        await userAccountRepository.UpdateAsync(userAccount, cancellationToken);

        return true;
    }
}
