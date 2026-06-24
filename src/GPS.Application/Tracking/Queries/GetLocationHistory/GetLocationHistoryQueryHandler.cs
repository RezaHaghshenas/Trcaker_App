using GPS.Application.Abstractions.Persistence;
using MediatR;

namespace GPS.Application.Tracking.Queries.GetLocationHistory;

public sealed class GetLocationHistoryQueryHandler(
    IDeviceRepository deviceRepository,
    ILocationPointRepository locationPointRepository) : IRequestHandler<GetLocationHistoryQuery, IReadOnlyList<TrackingLocationDto>?>
{
    public async Task<IReadOnlyList<TrackingLocationDto>?> Handle(
        GetLocationHistoryQuery request,
        CancellationToken cancellationToken)
    {
        var device = await deviceRepository.GetByIdentifierWithUserAccountAsync(
            request.DeviceIdentifier,
            cancellationToken);

        if (device is null)
        {
            return null;
        }

        var locationPoints = await locationPointRepository.GetByDeviceIdAsync(
            device.Id,
            request.From,
            request.To,
            cancellationToken);

        return locationPoints.Select(TrackingLocationDto.FromEntity).ToList();
    }
}
