using MediatR;

namespace GPS.Application.UserAccounts.Events;

public sealed class UserAccountCreatedEventHandler : INotificationHandler<UserAccountCreatedEvent>
{
    public Task Handle(UserAccountCreatedEvent notification, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
