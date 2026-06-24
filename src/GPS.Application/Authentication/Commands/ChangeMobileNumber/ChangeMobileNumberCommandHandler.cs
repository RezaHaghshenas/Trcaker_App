using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Authentication.Commands.ChangeMobileNumber;

public sealed class ChangeMobileNumberCommandHandler(
    SessionResolver sessionResolver,
    IUserAccountRepository userAccountRepository,
    IOtpCodeRepository otpCodeRepository,
    IUserSessionRepository userSessionRepository,
    ITokenGenerator tokenGenerator) : IRequestHandler<ChangeMobileNumberCommand>
{
    public async Task Handle(ChangeMobileNumberCommand request, CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);

        if (await userAccountRepository.ExistsByMobileNumberAsync(request.NewMobileNumber, cancellationToken))
        {
            throw new InvalidOperationException("A user account with this mobile number already exists.");
        }

        var now = DateTimeOffset.UtcNow;
        var otpCode = await otpCodeRepository.GetLatestActiveAsync(
            sessionUser.UserAccountId,
            sessionUser.MobileNumber,
            OtpPurpose.ChangeMobileNumber,
            now,
            cancellationToken);

        if (otpCode is null || otpCode.CodeHash != tokenGenerator.Hash(request.Code))
        {
            throw new UnauthorizedAccessException("Invalid OTP code.");
        }

        var userAccount = await userAccountRepository.GetByIdAsync(sessionUser.UserAccountId, cancellationToken);

        if (userAccount is null)
        {
            throw new UnauthorizedAccessException("Invalid or expired session.");
        }

        otpCode.UsedAt = now;
        userAccount.MobileNumber = request.NewMobileNumber.Trim();

        await otpCodeRepository.UpdateAsync(otpCode, cancellationToken);
        await userAccountRepository.UpdateAsync(userAccount, cancellationToken);
        await userSessionRepository.RevokeByUserAccountIdAsync(userAccount.Id, cancellationToken);
    }
}
