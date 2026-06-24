using GPS.Application.Abstractions.Caching;
using GPS.Application.Abstractions.Persistence;
using GPS.Application.Abstractions.Security;

namespace GPS.Application.Authentication;

public sealed class SessionResolver(
    IUserSessionRepository userSessionRepository,
    ITokenGenerator tokenGenerator,
    ICacheService cacheService)
{
    public async Task<SessionUser> ResolveAsync(string sessionToken, CancellationToken cancellationToken)
    {
        var tokenHash = tokenGenerator.Hash(sessionToken);
        var cacheKey = $"session:hash:{tokenHash}";

        var cachedUser = await cacheService.GetAsync<SessionUser>(cacheKey, cancellationToken);
        if (cachedUser is not null)
        {
            return cachedUser;
        }

        var session = await userSessionRepository.GetActiveByTokenHashAsync(
            tokenHash,
            DateTimeOffset.UtcNow,
            cancellationToken);

        if (session?.UserAccount is null || !session.UserAccount.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid or expired session.");
        }

        var hasActiveSubscription = session.UserAccount.Subscriptions.Any(sub =>
            (sub.Status == GPS.Domain.Enums.SubscriptionStatus.Active || sub.Status == GPS.Domain.Enums.SubscriptionStatus.Trial)
            && sub.EndsAt >= DateTimeOffset.UtcNow);

        if (!hasActiveSubscription)
        {
            throw new SubscriptionExpiredException();
        }

        var sessionUser = new SessionUser(
            session.UserAccount.Id,
            session.UserAccount.FullName,
            session.UserAccount.MobileNumber);

        await cacheService.SetAsync(cacheKey, sessionUser, TimeSpan.FromMinutes(5), cancellationToken);

        return sessionUser;
    }
}
