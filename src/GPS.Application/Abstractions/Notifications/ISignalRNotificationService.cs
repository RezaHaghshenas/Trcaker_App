using GPS.Application.LocationPoints;

namespace GPS.Application.Abstractions.Notifications;

public interface ISignalRNotificationService
{
    Task NotifyLocationRecordedAsync(Guid userAccountId, string deviceIdentifier, LocationPointDto locationPoint, CancellationToken cancellationToken = default);
}
