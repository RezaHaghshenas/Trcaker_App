using FluentValidation;

namespace GPS.Application.Tracking.Queries.GetLastLocation;

public sealed class GetLastLocationQueryValidator : AbstractValidator<GetLastLocationQuery>
{
    public GetLastLocationQueryValidator()
    {
        RuleFor(query => query.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);
    }
}
