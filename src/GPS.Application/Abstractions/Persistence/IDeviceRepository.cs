using GPS.Domain.Entities;

namespace GPS.Application.Abstractions.Persistence;

public interface IDeviceRepository
{
    Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Device?> GetByIdentifierWithUserAccountAsync(string deviceIdentifier, CancellationToken cancellationToken);
    Task<IReadOnlyList<Device>> GetListAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<Device>> GetListWithUserAccountAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
    Task<IReadOnlyList<Device>> GetByUserAccountIdAsync(Guid userAccountId, CancellationToken cancellationToken);
    Task<int> CountAsync(CancellationToken cancellationToken);
    Task<int> CountOnlineAsync(DateTimeOffset onlineSince, CancellationToken cancellationToken);
    Task<bool> ExistsByDeviceIdentifierAsync(string deviceIdentifier, CancellationToken cancellationToken);
    Task<bool> ExistsBySimCardMobileNumberAsync(string simCardMobileNumber, CancellationToken cancellationToken);
    Task<bool> ExistsByImeiAsync(string imei, CancellationToken cancellationToken);
    Task AddAsync(Device device, CancellationToken cancellationToken);
    Task UpdateAsync(Device device, CancellationToken cancellationToken);
}
