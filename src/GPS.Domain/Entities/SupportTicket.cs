using GPS.Domain.Common;
using GPS.Domain.Enums;

namespace GPS.Domain.Entities;

public sealed class SupportTicket : AuditableEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public Guid? DeviceId { get; set; }
    public Device? Device { get; set; }

    public string Subject { get; set; } = string.Empty;
    public SupportTicketStatus Status { get; set; } = SupportTicketStatus.Open;
    public DateTimeOffset? ClosedAt { get; set; }

    public ICollection<SupportTicketMessage> Messages { get; set; } = new List<SupportTicketMessage>();
}
