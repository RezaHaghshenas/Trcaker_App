using FluentValidation;

namespace GPS.Application.Authentication.Commands.RequestLoginOtp;

public sealed class RequestLoginOtpCommandValidator : AbstractValidator<RequestLoginOtpCommand>
{
    public RequestLoginOtpCommandValidator()
    {
        RuleFor(command => command.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(command => command.MobileNumber)
            .NotEmpty()
            .MaximumLength(32);
    }
}
