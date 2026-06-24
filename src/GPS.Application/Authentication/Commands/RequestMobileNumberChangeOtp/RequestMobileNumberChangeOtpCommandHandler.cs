using GPS.Application.Abstractions.Messaging;
using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;
using GPS.Domain.Entities;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.Authentication.Commands.RequestMobileNumberChangeOtp;

public sealed class RequestMobileNumberChangeOtpCommandHandler(
    SessionResolver sessionResolver,
    IUserAccountRepository userAccountRepository,
    IOtpCodeRepository otpCodeRepository,
    ITokenGenerator tokenGenerator,
    IOtpSender otpSender) : IRequestHandler<RequestMobileNumberChangeOtpCommand>
{
    public async Task Handle(RequestMobileNumberChangeOtpCommand request, CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);

        if (await userAccountRepository.ExistsByMobileNumberAsync(request.NewMobileNumber, cancellationToken))
        {
            throw new InvalidOperationException("A user account with this mobile number already exists.");
        }

        var code = OtpCodeFactory.Create();
        var otpCode = new OtpCode
        {
            UserAccountId = sessionUser.UserAccountId,
            MobileNumber = sessionUser.MobileNumber,
            CodeHash = tokenGenerator.Hash(code),
            Purpose = OtpPurpose.ChangeMobileNumber,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5)
        };

        await otpCodeRepository.AddAsync(otpCode, cancellationToken);
        await otpSender.SendAsync(sessionUser.MobileNumber, code, cancellationToken);
    }
}
