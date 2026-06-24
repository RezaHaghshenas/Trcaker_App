using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence.Repositories;

internal sealed class DeviceRepository(GpsDbContext dbContext) : IDeviceRepository
{
    public Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Devices
            .FirstOrDefaultAsync(device => device.Id == id, cancellationToken);
    }

    public Task<Device?> GetByIdentifierWithUserAccountAsync(
        string deviceIdentifier,
        CancellationToken cancellationToken)
    {
        return dbContext.Devices
            .Include(device => device.UserAccount)
            .FirstOrDefaultAsync(
                device => device.DeviceIdentifier == deviceIdentifier.Trim(),
                cancellationToken);
    }

    public async Task<IReadOnlyList<Device>> GetListAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return await dbContext.Devices
            .OrderByDescending(device => device.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Device>> GetListWithUserAccountAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        return await dbContext.Devices
            .Include(device => device.UserAccount)
            .OrderByDescending(device => device.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Device>> GetByUserAccountIdAsync(
        Guid userAccountId,
        CancellationToken cancellationToken)
    {
        return await dbContext.Devices
            .Where(device => device.UserAccountId == userAccountId)
            .OrderByDescending(device => device.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken)
    {
        return dbContext.Devices.CountAsync(cancellationToken);
    }

    public Task<int> CountOnlineAsync(DateTimeOffset onlineSince, CancellationToken cancellationToken)
    {
        return dbContext.Devices.CountAsync(
            device => device.LastSeenAt != null && device.LastSeenAt >= onlineSince,
            cancellationToken);
    }

    public Task<bool> ExistsByDeviceIdentifierAsync(
        string deviceIdentifier,
        CancellationToken cancellationToken)
    {
        return dbContext.Devices
            .AnyAsync(device => device.DeviceIdentifier == deviceIdentifier.Trim(), cancellationToken);
    }

    public Task<bool> ExistsBySimCardMobileNumberAsync(
        string simCardMobileNumber,
        CancellationToken cancellationToken)
    {
        return dbContext.Devices
            .AnyAsync(device => device.SimCardMobileNumber == simCardMobileNumber.Trim(), cancellationToken);
    }

    public Task<bool> ExistsByImeiAsync(string imei, CancellationToken cancellationToken)
    {
        return dbContext.Devices
            .AnyAsync(device => device.Imei == imei.Trim(), cancellationToken);
    }

    public async Task AddAsync(Device device, CancellationToken cancellationToken)
    {
        await dbContext.Devices.AddAsync(device, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Device device, CancellationToken cancellationToken)
    {
        dbContext.Devices.Update(device);
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
