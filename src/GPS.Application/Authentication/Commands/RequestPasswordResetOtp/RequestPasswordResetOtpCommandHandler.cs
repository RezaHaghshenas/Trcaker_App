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

        if (device?.UserAccount is null || !device.UserAccount.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid reset password information.");
        }

        // Apply rate-limiting: max 3 requests per 15 minutes, with cooldowns
        var now = DateTimeOffset.UtcNow;
        var fifteenMinutesAgo = now.AddMinutes(-15);
        var recentOtps = await otpCodeRepository.GetRecentOtpsAsync(
            device.UserAccountId,
            OtpPurpose.ResetPassword,
            fifteenMinutesAgo,
            cancellationToken);

        int requestCount = recentOtps.Count;
        if (requestCount >= 3)
        {
            throw new InvalidOperationException("شما به حداکثر تعداد درخواست‌های مجاز (۳ بار) رسیده‌اید. لطفاً ۱۵ دقیقه دیگر تلاش کنید.");
        }

        if (requestCount > 0)
        {
            var lastOtp = recentOtps[0];
            var timePassed = now - lastOtp.CreatedAt;

            if (requestCount == 1) // Enforcing 60 seconds cooldown for 2nd request
            {
                if (timePassed.TotalSeconds < 60)
                {
                    int waitSeconds = 60 - (int)timePassed.TotalSeconds;
                    throw new InvalidOperationException($"لطفاً {waitSeconds} ثانیه صبر کنید.");
                }
            }
            else if (requestCount == 2) // Enforcing 3 minutes (180s) cooldown for 3rd request
            {
                if (timePassed.TotalSeconds < 180)
                {
                    int waitSeconds = 180 - (int)timePassed.TotalSeconds;
                    throw new InvalidOperationException($"لطفاً {waitSeconds} ثانیه صبر کنید.");
                }
            }
        }

        var code = OtpCodeFactory.Create();
        var otpCode = new OtpCode
        {
            UserAccountId = device.UserAccountId,
            MobileNumber = device.UserAccount.MobileNumber,
            CodeHash = tokenGenerator.Hash(code),
            Purpose = OtpPurpose.ResetPassword,
            ExpiresAt = now.AddMinutes(5)
        };

        await otpCodeRepository.AddAsync(otpCode, cancellationToken);
        await otpSender.SendAsync(device.UserAccount.MobileNumber, code, cancellationToken);
    }
}
