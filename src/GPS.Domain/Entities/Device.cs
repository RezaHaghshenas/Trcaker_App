using GPS.Domain.Common;
using GPS.Domain.Enums;

namespace GPS.Domain.Entities;

public sealed class Device : AuditableEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }

    public string DeviceIdentifier { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string SimCardMobileNumber { get; set; } = string.Empty;
    public string? Imei { get; set; }
    public string? FirmwareVersion { get; set; }
    public DeviceStatus Status { get; set; } = DeviceStatus.PendingActivation;
    public DateTimeOffset? ActivatedAt { get; set; }
    public DateTimeOffset? LastSeenAt { get; set; }

    public Vehicle? Vehicle { get; set; }
    public ICollection<LocationPoint> LocationPoints { get; set; } = new List<LocationPoint>();
}
