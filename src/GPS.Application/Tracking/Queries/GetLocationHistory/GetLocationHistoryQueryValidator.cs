using FluentValidation;

namespace GPS.Application.Tracking.Queries.GetLocationHistory;

public sealed class GetLocationHistoryQueryValidator : AbstractValidator<GetLocationHistoryQuery>
{
    public GetLocationHistoryQueryValidator()
    {
        RuleFor(query => query.DeviceIdentifier)
            .NotEmpty()
            .MaximumLength(80);

        RuleFor(query => query.From)
            .NotEmpty();

        RuleFor(query => query.To)
            .NotEmpty()
            .GreaterThan(query => query.From);
    }
}
