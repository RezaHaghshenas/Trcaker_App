using FluentValidation;

namespace GPS.Application.Devices.Commands.CreateDevice;

public sealed class CreateDeviceCommandValidator : AbstractValidator<CreateDeviceCommand>
{
    public CreateDeviceCommandValidator()
    {
        RuleFor(command => command.UserAccountId)
            .NotEmpty();

        RuleFor(command => command.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128);

        RuleFor(command => command.SimCardMobileNumber)
            .NotEmpty()
            .MaximumLength(32);

        RuleFor(command => command.Imei)
            .MaximumLength(32);

        RuleFor(command => command.FirmwareVersion)
            .MaximumLength(40);
    }
}
