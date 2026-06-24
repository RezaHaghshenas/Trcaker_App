using GPS.Domain.Entities;

namespace GPS.Application.Abstractions.Persistence;

public interface IUserSessionRepository
{
    Task<UserSession?> GetActiveByTokenHashAsync(
        string tokenHash,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    Task AddAsync(UserSession session, CancellationToken cancellationToken);
    Task RevokeByUserAccountIdAsync(Guid userAccountId, CancellationToken cancellationToken);
}
