using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
{
    public void Configure(EntityTypeBuilder<OtpCode> builder)
    {
        builder.ToTable("otp_codes");
        builder.HasKey(otpCode => otpCode.Id);

        builder.Property(otpCode => otpCode.MobileNumber).HasMaxLength(32).IsRequired();
        builder.Property(otpCode => otpCode.CodeHash).HasMaxLength(128).IsRequired();
        builder.Property(otpCode => otpCode.Purpose).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(otpCode => otpCode.ExpiresAt).IsRequired();
        builder.Property(otpCode => otpCode.CreatedAt).IsRequired();

        builder.HasIndex(otpCode => new { otpCode.UserAccountId, otpCode.MobileNumber, otpCode.Purpose });

        builder
            .HasOne(otpCode => otpCode.UserAccount)
            .WithMany(account => account.OtpCodes)
            .HasForeignKey(otpCode => otpCode.UserAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
