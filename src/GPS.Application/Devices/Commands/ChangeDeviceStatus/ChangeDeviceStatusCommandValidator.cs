using FluentValidation;

namespace GPS.Application.Devices.Commands.ChangeDeviceStatus;

public sealed class ChangeDeviceStatusCommandValidator : AbstractValidator<ChangeDeviceStatusCommand>
{
    public ChangeDeviceStatusCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();

        RuleFor(command => command.Status)
            .IsInEnum();
    }
}
