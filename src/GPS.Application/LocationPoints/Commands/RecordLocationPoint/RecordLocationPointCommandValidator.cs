using FluentValidation;

namespace GPS.Application.LocationPoints.Commands.RecordLocationPoint;

public sealed class RecordLocationPointCommandValidator : AbstractValidator<RecordLocationPointCommand>
{
    public RecordLocationPointCommandValidator()
    {
        RuleFor(command => command.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(command => command.RecordedAt)
            .NotEmpty();

        RuleFor(command => command.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(command => command.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(command => command.SpeedKph)
            .GreaterThanOrEqualTo(0)
            .When(command => command.SpeedKph.HasValue);

        RuleFor(command => command.Heading)
            .InclusiveBetween(0, 360)
            .When(command => command.Heading.HasValue);

        RuleFor(command => command.Satellites)
            .InclusiveBetween(0, 64)
            .When(command => command.Satellites.HasValue);
    }
}
