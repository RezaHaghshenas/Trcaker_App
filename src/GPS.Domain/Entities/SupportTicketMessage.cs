using GPS.Domain.Common;

namespace GPS.Domain.Entities;

public sealed class SupportTicketMessage : AuditableEntity
{
    public Guid SupportTicketId { get; set; }
    public SupportTicket? SupportTicket { get; set; }

    public Guid? UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public bool IsFromSupport { get; set; }
    public string Body { get; set; } = string.Empty;
}
