using GPS.Domain.Common;

namespace GPS.Domain.Entities;

public sealed class UserAccount : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string MobileNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public ICollection<Device> Devices { get; set; } = new List<Device>();
    public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    public ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
}
