using FluentValidation;

namespace GPS.Application.Authentication.Commands.RequestMobileNumberChangeOtp;

public sealed class RequestMobileNumberChangeOtpCommandValidator : AbstractValidator<RequestMobileNumberChangeOtpCommand>
{
    public RequestMobileNumberChangeOtpCommandValidator()
    {
        RuleFor(command => command.SessionToken)
            .NotEmpty();

        RuleFor(command => command.NewMobileNumber)
            .NotEmpty()
            .MaximumLength(32);
    }
}
