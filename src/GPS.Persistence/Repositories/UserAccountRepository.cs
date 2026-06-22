using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence.Repositories;

internal sealed class UserAccountRepository(GpsDbContext dbContext) : IUserAccountRepository
{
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
}
