using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.ToTable("user_sessions");
        builder.HasKey(session => session.Id);

        builder.Property(session => session.TokenHash).HasMaxLength(128).IsRequired();
        builder.Property(session => session.ExpiresAt).IsRequired();
        builder.Property(session => session.CreatedAt).IsRequired();

        builder.HasIndex(session => session.TokenHash).IsUnique();
        builder.HasIndex(session => new { session.UserAccountId, session.RevokedAt });

        builder
            .HasOne(session => session.UserAccount)
            .WithMany(account => account.Sessions)
            .HasForeignKey(session => session.UserAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
