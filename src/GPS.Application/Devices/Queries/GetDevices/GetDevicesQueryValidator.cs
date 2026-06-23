using FluentValidation;

namespace GPS.Application.Devices.Queries.GetDevices;

public sealed class GetDevicesQueryValidator : AbstractValidator<GetDevicesQuery>
{
    public GetDevicesQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}
