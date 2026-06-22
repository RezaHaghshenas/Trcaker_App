using GPS.Domain.Entities;

namespace GPS.Application.Abstractions.Persistence;

public interface IUserAccountRepository
{
    Task<bool> ExistsByMobileNumberAsync(string mobileNumber, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task AddAsync(UserAccount userAccount, CancellationToken cancellationToken);
}
