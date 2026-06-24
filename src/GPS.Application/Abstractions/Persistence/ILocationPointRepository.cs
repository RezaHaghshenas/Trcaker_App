using GPS.Domain.Entities;

namespace GPS.Application.Abstractions.Persistence;

public interface ILocationPointRepository
{
    Task AddAsync(LocationPoint locationPoint, CancellationToken cancellationToken);
}
