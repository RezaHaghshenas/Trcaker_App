using FluentValidation;

namespace GPS.Application.AppBackend.Queries.GetAppHome;

public sealed class GetAppHomeQueryValidator : AbstractValidator<GetAppHomeQuery>
{
    public GetAppHomeQueryValidator()
    {
        RuleFor(query => query.SessionToken)
            .NotEmpty();
    }
}
