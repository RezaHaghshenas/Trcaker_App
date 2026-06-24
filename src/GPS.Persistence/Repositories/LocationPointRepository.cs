using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;

namespace GPS.Persistence.Repositories;

internal sealed class LocationPointRepository(GpsDbContext dbContext) : ILocationPointRepository
{
    public async Task AddAsync(LocationPoint locationPoint, CancellationToken cancellationToken)
    {
        await dbContext.LocationPoints.AddAsync(locationPoint, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
