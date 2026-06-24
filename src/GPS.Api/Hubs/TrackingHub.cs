using GPS.Application.Authentication;
using Microsoft.AspNetCore.SignalR;

namespace GPS.Api.Hubs;

public sealed class TrackingHub(SessionResolver sessionResolver) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext();
        var token = httpContext?.Request.Query["token"].ToString();

        if (string.IsNullOrWhiteSpace(token))
        {
            Context.Abort();
            return;
        }

        try
        {
            var sessionUser = await sessionResolver.ResolveAsync(token, Context.ConnectionAborted);
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{sessionUser.UserAccountId}");
            await base.OnConnectedAsync();
        }
        catch (UnauthorizedAccessException)
        {
            Context.Abort();
        }
    }
}
