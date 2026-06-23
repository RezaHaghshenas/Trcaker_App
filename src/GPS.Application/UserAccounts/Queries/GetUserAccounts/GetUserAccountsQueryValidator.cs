using FluentValidation;

namespace GPS.Application.UserAccounts.Queries.GetUserAccounts;

public sealed class GetUserAccountsQueryValidator : AbstractValidator<GetUserAccountsQuery>
{
    public GetUserAccountsQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(query => query.PageSize)
            .InclusiveBetween(1, 100);
    }
}
