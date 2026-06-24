using GPS.Domain.Common;
using GPS.Domain.Enums;

namespace GPS.Domain.Entities;

public sealed class OtpCode : AuditableEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }

    public string MobileNumber { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public OtpPurpose Purpose { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
}
