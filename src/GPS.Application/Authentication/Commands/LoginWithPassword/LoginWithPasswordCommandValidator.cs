using FluentValidation;

namespace GPS.Application.Authentication.Commands.LoginWithPassword;

public sealed class LoginWithPasswordCommandValidator : AbstractValidator<LoginWithPasswordCommand>
{
    public LoginWithPasswordCommandValidator()
    {
        RuleFor(command => command.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(command => command.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}
