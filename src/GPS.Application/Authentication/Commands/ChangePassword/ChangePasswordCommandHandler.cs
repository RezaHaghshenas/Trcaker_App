using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using MediatR;

namespace GPS.Application.Authentication.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    SessionResolver sessionResolver,
    IUserAccountRepository userAccountRepository,
    IUserSessionRepository userSessionRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<ChangePasswordCommand>
{
    public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);
        var userAccount = await userAccountRepository.GetByIdAsync(sessionUser.UserAccountId, cancellationToken);

        if (userAccount is null || !passwordHasher.Verify(request.CurrentPassword, userAccount.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid current password.");
        }

        userAccount.PasswordHash = passwordHasher.Hash(request.NewPassword);

        await userAccountRepository.UpdateAsync(userAccount, cancellationToken);
        await userSessionRepository.RevokeByUserAccountIdAsync(userAccount.Id, cancellationToken);
    }
}
