using MediatR;

namespace GPS.Application.UserAccounts.Events;

public sealed record UserAccountCreatedEvent(Guid UserAccountId) : INotification;
