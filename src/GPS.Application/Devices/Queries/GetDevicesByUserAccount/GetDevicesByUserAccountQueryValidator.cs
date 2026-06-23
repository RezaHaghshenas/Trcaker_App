using FluentValidation;

namespace GPS.Application.Devices.Queries.GetDevicesByUserAccount;

public sealed class GetDevicesByUserAccountQueryValidator : AbstractValidator<GetDevicesByUserAccountQuery>
{
    public GetDevicesByUserAccountQueryValidator()
    {
        RuleFor(query => query.UserAccountId)
            .NotEmpty();
    }
}
