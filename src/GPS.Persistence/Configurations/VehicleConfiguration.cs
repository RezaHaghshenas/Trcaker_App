using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("vehicles");
        builder.HasKey(vehicle => vehicle.Id);

        builder.Property(vehicle => vehicle.DisplayName).HasMaxLength(120).IsRequired();
        builder.Property(vehicle => vehicle.VehicleType).HasMaxLength(40).IsRequired();
        builder.Property(vehicle => vehicle.PlateNumber).HasMaxLength(32);
        builder.Property(vehicle => vehicle.Brand).HasMaxLength(80);
        builder.Property(vehicle => vehicle.Model).HasMaxLength(80);
        builder.Property(vehicle => vehicle.Color).HasMaxLength(40);
        builder.Property(vehicle => vehicle.CreatedAt).IsRequired();

        builder.HasIndex(vehicle => vehicle.DeviceId).IsUnique();
        builder.HasIndex(vehicle => vehicle.PlateNumber);

        builder
            .HasOne(vehicle => vehicle.Device)
            .WithOne(device => device.Vehicle)
            .HasForeignKey<Vehicle>(vehicle => vehicle.DeviceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
