using FluentValidation;

namespace GPS.Application.AppBackend.Queries.GetAppDevices;

public sealed class GetAppDevicesQueryValidator : AbstractValidator<GetAppDevicesQuery>
{
    public GetAppDevicesQueryValidator()
    {
        RuleFor(query => query.SessionToken)
            .NotEmpty();
    }
}
