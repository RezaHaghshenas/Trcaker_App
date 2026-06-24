using FluentValidation;

namespace GPS.Application.Authentication.Commands.ResetPassword;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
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

        RuleFor(command => command.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128);
    }
}
