using GPS.Domain.Entities;

namespace GPS.Application.Abstractions.Persistence;

public interface ILocationPointRepository
{
    Task<LocationPoint?> GetLastByDeviceIdAsync(Guid deviceId, CancellationToken cancellationToken);
    Task<IReadOnlyList<LocationPoint>> GetByDeviceIdAsync(
        Guid deviceId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<LocationPoint>> GetLastByDeviceIdsAsync(
        IReadOnlyCollection<Guid> deviceIds,
        CancellationToken cancellationToken);

    Task<int> CountSinceAsync(DateTimeOffset since, CancellationToken cancellationToken);
    Task AddAsync(LocationPoint locationPoint, CancellationToken cancellationToken);
}
