using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence.Repositories;

internal sealed class UserSessionRepository(GpsDbContext dbContext) : IUserSessionRepository
{
    public Task<UserSession?> GetActiveByTokenHashAsync(
        string tokenHash,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        return dbContext.UserSessions
            .Include(session => session.UserAccount)
                .ThenInclude(account => account!.Subscriptions)
            .FirstOrDefaultAsync(
                session => session.TokenHash == tokenHash
                    && session.RevokedAt == null
                    && session.ExpiresAt > now,
                cancellationToken);
    }

    public async Task AddAsync(UserSession session, CancellationToken cancellationToken)
    {
        await dbContext.UserSessions.AddAsync(session, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RevokeByUserAccountIdAsync(Guid userAccountId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        await dbContext.UserSessions
            .Where(session => session.UserAccountId == userAccountId && session.RevokedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(session => session.RevokedAt, now),
                cancellationToken);
    }
}
