using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.UserAccounts.Commands.UpdateUserAccount;

public sealed class UpdateUserAccountCommandHandler(
    IUserAccountRepository userAccountRepository) : IRequestHandler<UpdateUserAccountCommand, UserAccountDto?>
{
    public async Task<UserAccountDto?> Handle(
        UpdateUserAccountCommand request,
        CancellationToken cancellationToken)
    {
        var userAccount = await userAccountRepository.GetByIdAsync(request.Id, cancellationToken);

        if (userAccount is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(request.Email)
            && request.Email != userAccount.Email
            && await userAccountRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new InvalidOperationException("A user account with this email already exists.");
        }

        userAccount.FullName = request.FullName.Trim();
        userAccount.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();

        await userAccountRepository.UpdateAsync(userAccount, cancellationToken);

        return UserAccountDto.FromEntity(userAccount);
    }
}
