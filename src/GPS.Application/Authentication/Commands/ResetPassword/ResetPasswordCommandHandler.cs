using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Authentication.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler(
    IDeviceRepository deviceRepository,
    IOtpCodeRepository otpCodeRepository,
    IUserAccountRepository userAccountRepository,
    IUserSessionRepository userSessionRepository,
    IPasswordHasher passwordHasher,
    ITokenGenerator tokenGenerator) : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device?.UserAccount is null
            || !device.UserAccount.IsActive
            || device.UserAccount.MobileNumber != request.MobileNumber.Trim())
        {
            throw new UnauthorizedAccessException("Invalid reset password information.");
        }

        var now = DateTimeOffset.UtcNow;
        var otpCode = await otpCodeRepository.GetLatestActiveAsync(
            device.UserAccountId,
            device.UserAccount.MobileNumber,
            OtpPurpose.ResetPassword,
            now,
            cancellationToken);

        if (otpCode is null || otpCode.CodeHash != tokenGenerator.Hash(request.Code))
        {
            throw new UnauthorizedAccessException("Invalid OTP code.");
        }

        otpCode.UsedAt = now;
        device.UserAccount.PasswordHash = passwordHasher.Hash(request.NewPassword);

        await otpCodeRepository.UpdateAsync(otpCode, cancellationToken);
        await userAccountRepository.UpdateAsync(device.UserAccount, cancellationToken);
        await userSessionRepository.RevokeByUserAccountIdAsync(device.UserAccountId, cancellationToken);
    }
}
