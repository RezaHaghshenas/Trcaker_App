using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("devices");
        builder.HasKey(device => device.Id);

        builder.Property(device => device.DeviceIdentifier).HasMaxLength(80).IsRequired();
        builder.Property(device => device.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(device => device.SimCardMobileNumber).HasMaxLength(32).IsRequired();
        builder.Property(device => device.Imei).HasMaxLength(32);
        builder.Property(device => device.FirmwareVersion).HasMaxLength(40);
        builder.Property(device => device.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(device => device.CreatedAt).IsRequired();

        builder.HasIndex(device => device.DeviceIdentifier).IsUnique();
        builder.HasIndex(device => device.SimCardMobileNumber).IsUnique();
        builder.HasIndex(device => device.Imei).IsUnique().HasFilter("\"Imei\" IS NOT NULL");
        builder.HasIndex(device => new { device.UserAccountId, device.Status });

        builder
            .HasOne(device => device.UserAccount)
            .WithMany(account => account.Devices)
            .HasForeignKey(device => device.UserAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
