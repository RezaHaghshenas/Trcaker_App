using FluentValidation;

namespace GPS.Application.UserAccounts.Commands.DeactivateUserAccount;

public sealed class DeactivateUserAccountCommandValidator : AbstractValidator<DeactivateUserAccountCommand>
{
    public DeactivateUserAccountCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();
    }
}
