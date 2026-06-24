using GPS.Application.Abstractions.Persistence;
using GPS.Application.Authentication;
using MediatR;

namespace GPS.Application.AppBackend.Queries.GetAppProfile;

public sealed class GetAppProfileQueryHandler(
    SessionResolver sessionResolver,
    IUserAccountRepository userAccountRepository) : IRequestHandler<GetAppProfileQuery, AppProfileDto>
{
    public async Task<AppProfileDto> Handle(GetAppProfileQuery request, CancellationToken cancellationToken)
    {
        var sessionUser = await sessionResolver.ResolveAsync(request.SessionToken, cancellationToken);
        var userAccount = await userAccountRepository.GetByIdAsync(sessionUser.UserAccountId, cancellationToken);

        if (userAccount is null || !userAccount.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired session.");
        }

        return new AppProfileDto(
            userAccount.Id,
            userAccount.FullName,
            userAccount.MobileNumber,
            userAccount.Email,
            userAccount.IsActive);
    }
}
