using FluentValidation;

namespace GPS.Application.Tracking.Queries.GetMyTrackedDevices;

public sealed class GetMyTrackedDevicesQueryValidator : AbstractValidator<GetMyTrackedDevicesQuery>
{
    public GetMyTrackedDevicesQueryValidator()
    {
        RuleFor(query => query.SessionToken)
            .NotEmpty();
    }
}
