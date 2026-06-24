using GPS.Api.Hubs;
using GPS.Application.Abstractions.Notifications;
using GPS.Application.LocationPoints;
using Microsoft.AspNetCore.SignalR;

namespace GPS.Api.Notifications;

public sealed class SignalRNotificationService(IHubContext<TrackingHub> hubContext) : ISignalRNotificationService
{
    public async Task NotifyLocationRecordedAsync(
        Guid userAccountId, 
        string deviceIdentifier, 
        LocationPointDto locationPoint, 
        CancellationToken cancellationToken = default)
    {
        var groupName = $"user_{userAccountId}";
        
        await hubContext.Clients.Group(groupName).SendAsync(
            "ReceiveLocationUpdate", 
            deviceIdentifier, 
            locationPoint, 
            cancellationToken);
    }
}
