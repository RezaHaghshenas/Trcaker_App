using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;

namespace GPS.Application.Authentication;

public sealed class SessionResolver(
    IUserSessionRepository userSessionRepository,
    ITokenGenerator tokenGenerator)
{
    public async Task<SessionUser> ResolveAsync(string sessionToken, CancellationToken cancellationToken)
    {
        var session = await userSessionRepository.GetActiveByTokenHashAsync(
            tokenGenerator.Hash(sessionToken),
            DateTimeOffset.UtcNow,
            cancellationToken);

        if (session?.UserAccount is null || !session.UserAccount.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired session.");
        }

        return new SessionUser(
            session.UserAccount.Id,
            session.UserAccount.FullName,
            session.UserAccount.MobileNumber);
    }
}
