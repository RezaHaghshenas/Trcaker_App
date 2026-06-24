using FluentValidation;

namespace GPS.Application.DevicePresence.Queries.GetDevicePresence;

public sealed class GetDevicePresenceQueryValidator : AbstractValidator<GetDevicePresenceQuery>
{
    public GetDevicePresenceQueryValidator()
    {
        RuleFor(query => query.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);
    }
}
