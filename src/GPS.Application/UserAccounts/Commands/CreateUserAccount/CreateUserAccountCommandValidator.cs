using FluentValidation;

namespace GPS.Application.UserAccounts.Commands.CreateUserAccount;

public sealed class CreateUserAccountCommandValidator : AbstractValidator<CreateUserAccountCommand>
{
    public CreateUserAccountCommandValidator()
    {
        RuleFor(command => command.FullName)
            .NotEmpty()
            .MaximumLength(160);

        RuleFor(command => command.MobileNumber)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(command => command.Email)
            .EmailAddress()
            .MaximumLength(254)
            .When(command => !string.IsNullOrWhiteSpace(command.Email));

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128);
    }
}
