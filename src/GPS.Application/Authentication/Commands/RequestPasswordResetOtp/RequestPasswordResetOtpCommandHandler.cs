using GPS.Application.Abstractions.Messaging;
using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Entities;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Authentication.Commands.RequestPasswordResetOtp;

public sealed class RequestPasswordResetOtpCommandHandler(
    IDeviceRepository deviceRepository,
    IOtpCodeRepository otpCodeRepository,
    ITokenGenerator tokenGenerator,
    IOtpSender otpSender) : IRequestHandler<RequestPasswordResetOtpCommand>
{
    public async Task Handle(RequestPasswordResetOtpCommand request, CancellationToken cancellationToken)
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

        var code = OtpCodeFactory.Create();
        var otpCode = new OtpCode
        {
            UserAccountId = device.UserAccountId,
            MobileNumber = device.UserAccount.MobileNumber,
            CodeHash = tokenGenerator.Hash(code),
            Purpose = OtpPurpose.ResetPassword,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5)
        };

        await otpCodeRepository.AddAsync(otpCode, cancellationToken);
        await otpSender.SendAsync(device.UserAccount.MobileNumber, code, cancellationToken);
    }
}
