using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Entities;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Authentication.Commands.VerifyLoginOtp;

public sealed class VerifyLoginOtpCommandHandler(
    IDeviceRepository deviceRepository,
    IOtpCodeRepository otpCodeRepository,
    IUserSessionRepository userSessionRepository,
    ITokenGenerator tokenGenerator) : IRequestHandler<VerifyLoginOtpCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(VerifyLoginOtpCommand request, CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device?.UserAccount is null
            || !device.UserAccount.IsActive
            || device.UserAccount.MobileNumber != request.MobileNumber.Trim())
        {
            throw new UnauthorizedAccessException("Invalid login information.");
        }

        var now = DateTimeOffset.UtcNow;
        var otpCode = await otpCodeRepository.GetLatestActiveAsync(
            device.UserAccountId,
            device.UserAccount.MobileNumber,
            OtpPurpose.Login,
            now,
            cancellationToken);

        if (otpCode is null || otpCode.CodeHash != tokenGenerator.Hash(request.Code))
        {
            throw new UnauthorizedAccessException("Invalid OTP code.");
        }

        otpCode.UsedAt = now;
        await otpCodeRepository.UpdateAsync(otpCode, cancellationToken);

        var token = tokenGenerator.CreateToken();
        var expiresAt = now.AddHours(24);
        var session = new UserSession
        {
            UserAccountId = device.UserAccountId,
            TokenHash = tokenGenerator.Hash(token),
            ExpiresAt = expiresAt
        };

        await userSessionRepository.AddAsync(session, cancellationToken);

        return new AuthResponse(
            token,
            expiresAt,
            device.UserAccount.Id,
            device.UserAccount.FullName,
            device.UserAccount.MobileNumber,
            device.Id,
            device.DeviceIdentifier);
    }
}
