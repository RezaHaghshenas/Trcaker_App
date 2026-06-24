using GPS.Domain.Common;

namespace GPS.Domain.Entities;

public sealed class UserSession : AuditableEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }

    public string TokenHash { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
}
