using FluentValidation;

namespace GPS.Application.UserAccounts.Commands.UpdateUserAccount;

public sealed class UpdateUserAccountCommandValidator : AbstractValidator<UpdateUserAccountCommand>
{
    public UpdateUserAccountCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();

        RuleFor(command => command.FullName)
            .NotEmpty()
            .MaximumLength(160);

        RuleFor(command => command.Email)
            .EmailAddress()
            .MaximumLength(254)
            .When(command => !string.IsNullOrWhiteSpace(command.Email));
    }
}
