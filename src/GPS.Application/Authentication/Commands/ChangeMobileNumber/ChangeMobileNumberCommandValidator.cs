using FluentValidation;

namespace GPS.Application.Authentication.Commands.ChangeMobileNumber;

public sealed class ChangeMobileNumberCommandValidator : AbstractValidator<ChangeMobileNumberCommand>
{
    public ChangeMobileNumberCommandValidator()
    {
        RuleFor(command => command.SessionToken)
            .NotEmpty();

        RuleFor(command => command.NewMobileNumber)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(command => command.Code)
            .NotEmpty()
            .Length(6);
    }
}
