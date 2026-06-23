using FluentValidation;

namespace GPS.Application.Devices.Commands.UpdateDevice;

public sealed class UpdateDeviceCommandValidator : AbstractValidator<UpdateDeviceCommand>
{
    public UpdateDeviceCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty();

        RuleFor(command => command.SimCardMobileNumber)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(command => command.Imei)
            .MaximumLength(32);

        RuleFor(command => command.FirmwareVersion)
            .MaximumLength(40);
    }
}
