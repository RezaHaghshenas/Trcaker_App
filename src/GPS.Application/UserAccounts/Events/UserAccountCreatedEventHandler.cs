using GPS.Application.Abstractions.Persistence;
using GPS.Domain.Entities;
using GPS.Domain.Enums;
using MediatR;

namespace GPS.Application.UserAccounts.Events;

public sealed class UserAccountCreatedEventHandler(IUserAccountRepository userAccountRepository) : INotificationHandler<UserAccountCreatedEvent>
{
    public async Task Handle(UserAccountCreatedEvent notification, CancellationToken cancellationToken)
    {
        var subscription = new Subscription
        {
            UserAccountId = notification.UserAccountId,
            Status = SubscriptionStatus.Active,
            StartsAt = DateTimeOffset.UtcNow,
            EndsAt = DateTimeOffset.UtcNow.AddYears(1),
            IsTrial = true
        };

        await userAccountRepository.AddSubscriptionAsync(subscription, cancellationToken);
    }
}
