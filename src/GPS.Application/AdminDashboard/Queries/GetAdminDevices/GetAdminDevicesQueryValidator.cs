using FluentValidation;

namespace GPS.Application.AdminDashboard.Queries.GetAdminDevices;

public sealed class GetAdminDevicesQueryValidator : AbstractValidator<GetAdminDevicesQuery>
{
    public GetAdminDevicesQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}
