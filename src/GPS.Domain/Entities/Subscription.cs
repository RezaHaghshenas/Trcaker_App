using GPS.Domain.Common;
using GPS.Domain.Enums;

namespace GPS.Domain.Entities;

public sealed class Subscription : AuditableEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Trial;
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }
    public bool IsTrial { get; set; }
    public string? PaymentReference { get; set; }
    public decimal? PaidAmount { get; set; }
    public string? Currency { get; set; }
}
