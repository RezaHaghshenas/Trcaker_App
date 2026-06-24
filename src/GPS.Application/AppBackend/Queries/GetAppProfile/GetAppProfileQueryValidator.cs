using FluentValidation;

namespace GPS.Application.AppBackend.Queries.GetAppProfile;

public sealed class GetAppProfileQueryValidator : AbstractValidator<GetAppProfileQuery>
{
    public GetAppProfileQueryValidator()
    {
        RuleFor(query => query.SessionToken)
            .NotEmpty();
    }
}
