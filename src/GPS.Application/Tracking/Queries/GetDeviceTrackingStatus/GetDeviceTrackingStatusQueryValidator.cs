using FluentValidation;

namespace GPS.Application.Tracking.Queries.GetDeviceTrackingStatus;

public sealed class GetDeviceTrackingStatusQueryValidator : AbstractValidator<GetDeviceTrackingStatusQuery>
{
    public GetDeviceTrackingStatusQueryValidator()
    {
        RuleFor(query => query.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);
    }
}
