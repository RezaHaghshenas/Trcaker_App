using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence.Repositories;

internal sealed class UserAccountRepository(GpsDbContext dbContext) : IUserAccountRepository
{
    public Task<UserAccount?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts
            .FirstOrDefaultAsync(account => account.Id == id, cancellationToken);
    }

    public Task<UserAccount?> GetByMobileNumberAsync(string mobileNumber, CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts
            .FirstOrDefaultAsync(account => account.MobileNumber == mobileNumber.Trim(), cancellationToken);
    }

    public async Task<IReadOnlyList<UserAccount>> GetListAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return await dbContext.UserAccounts
            .OrderByDescending(account => account.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts.CountAsync(cancellationToken);
    }

    public Task<int> CountActiveAsync(CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts.CountAsync(account => account.IsActive, cancellationToken);
    }

    public Task<bool> ExistsByMobileNumberAsync(string mobileNumber, CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts
            .AnyAsync(account => account.MobileNumber == mobileNumber.Trim(), cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return dbContext.UserAccounts
            .AnyAsync(account => account.Email == email.Trim(), cancellationToken);
    }

    public async Task AddAsync(UserAccount userAccount, CancellationToken cancellationToken)
    {
        await dbContext.UserAccounts.AddAsync(userAccount, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(UserAccount userAccount, CancellationToken cancellationToken)
    {
        dbContext.UserAccounts.Update(userAccount);
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddSubscriptionAsync(Subscription subscription, CancellationToken cancellationToken)
    {
        await dbContext.Subscriptions.AddAsync(subscription, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
