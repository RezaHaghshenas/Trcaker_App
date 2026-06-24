using FluentValidation;

namespace GPS.Application.Authentication.Commands.VerifyLoginOtp;

public sealed class VerifyLoginOtpCommandValidator : AbstractValidator<VerifyLoginOtpCommand>
{
    public VerifyLoginOtpCommandValidator()
    {
        RuleFor(command => command.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(command => command.MobileNumber)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(command => command.Code)
            .NotEmpty()
            .Length(6);
    }
}
