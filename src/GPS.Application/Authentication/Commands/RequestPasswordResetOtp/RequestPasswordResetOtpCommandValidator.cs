using FluentValidation;

namespace GPS.Application.Authentication.Commands.RequestPasswordResetOtp;

public sealed class RequestPasswordResetOtpCommandValidator : AbstractValidator<RequestPasswordResetOtpCommand>
{
    public RequestPasswordResetOtpCommandValidator()
    {
        RuleFor(command => command.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);
    }
}
