using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ToTable("user_accounts");
        builder.HasKey(account => account.Id);

        builder.Property(account => account.FullName).HasMaxLength(160).IsRequired();
        builder.Property(account => account.MobileNumber).HasMaxLength(32).IsRequired();
        builder.Property(account => account.Email).HasMaxLength(254);
        builder.Property(account => account.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(account => account.CreatedAt).IsRequired();

        builder.HasIndex(account => account.MobileNumber).IsUnique();
        builder.HasIndex(account => account.Email).IsUnique().HasFilter("\"Email\" IS NOT NULL");
    }
}
