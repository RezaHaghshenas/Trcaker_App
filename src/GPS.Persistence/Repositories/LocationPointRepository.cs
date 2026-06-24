using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence.Repositories;

internal sealed class LocationPointRepository(GpsDbContext dbContext) : ILocationPointRepository
{
    public Task<LocationPoint?> GetLastByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        return dbContext.LocationPoints
            .Where(point => point.DeviceId == deviceId)
            .OrderByDescending(point => point.RecordedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LocationPoint>> GetByDeviceIdAsync(
        Guid deviceId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        return await dbContext.LocationPoints
            .Where(point => point.DeviceId == deviceId
                && point.RecordedAt >= from
                && point.RecordedAt <= to)
            .OrderBy(point => point.RecordedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LocationPoint>> GetLastByDeviceIdsAsync(
        IReadOnlyCollection<Guid> deviceIds,
        CancellationToken cancellationToken)
    {
        return await dbContext.LocationPoints
            .Where(point => deviceIds.Contains(point.DeviceId))
            .GroupBy(point => point.DeviceId)
            .Select(group => group.OrderByDescending(point => point.RecordedAt).First())
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountSinceAsync(DateTimeOffset since, CancellationToken cancellationToken)
    {
        return dbContext.LocationPoints
            .CountAsync(point => point.RecordedAt >= since, cancellationToken);
    }

    public async Task AddAsync(LocationPoint locationPoint, CancellationToken cancellationToken)
    {
        await dbContext.LocationPoints.AddAsync(locationPoint, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
