using GPS.Domain.Common;

namespace GPS.Domain.Entities;

public sealed class Vehicle : AuditableEntity
{
    public Guid DeviceId { get; set; }
    public Device? Device { get; set; }

    public string DisplayName { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string? PlateNumber { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? ModelYear { get; set; }
    public string? Color { get; set; }
}
