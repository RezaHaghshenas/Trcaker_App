using GPS.Domain.Common;

namespace GPS.Domain.Entities;

public sealed class LocationPoint : AuditableEntity
{
    public Guid DeviceId { get; set; }
    public Device? Device { get; set; }

    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal? SpeedKph { get; set; }
    public decimal? HeadingDegrees { get; set; }
    public decimal? AltitudeMeters { get; set; }
    public int? Satellites { get; set; }
    public decimal? AccuracyMeters { get; set; }
    public DateTimeOffset RecordedAt { get; set; }
    public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
    public string? RawPayload { get; set; }
}
