using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class LocationPointConfiguration : IEntityTypeConfiguration<LocationPoint>
{
    public void Configure(EntityTypeBuilder<LocationPoint> builder)
    {
        builder.ToTable("location_points");
        builder.HasKey(point => point.Id);

        builder.Property(point => point.Latitude).HasPrecision(9, 6).IsRequired();
        builder.Property(point => point.Longitude).HasPrecision(9, 6).IsRequired();
        builder.Property(point => point.SpeedKph).HasPrecision(7, 2);
        builder.Property(point => point.HeadingDegrees).HasPrecision(6, 2);
        builder.Property(point => point.AltitudeMeters).HasPrecision(8, 2);
        builder.Property(point => point.Satellites);
        builder.Property(point => point.AccuracyMeters).HasPrecision(8, 2);
        builder.Property(point => point.RecordedAt).IsRequired();
        builder.Property(point => point.ReceivedAt).IsRequired();
        builder.Property(point => point.RawPayload).HasMaxLength(2048);
        builder.Property(point => point.CreatedAt).IsRequired();

        builder.HasIndex(point => new { point.DeviceId, point.RecordedAt });
        builder.HasIndex(point => point.RecordedAt);

        builder
            .HasOne(point => point.Device)
            .WithMany(device => device.LocationPoints)
            .HasForeignKey(point => point.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
