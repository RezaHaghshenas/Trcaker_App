using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("subscriptions");
        builder.HasKey(subscription => subscription.Id);

        builder.Property(subscription => subscription.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(subscription => subscription.StartsAt).IsRequired();
        builder.Property(subscription => subscription.EndsAt).IsRequired();
        builder.Property(subscription => subscription.PaymentReference).HasMaxLength(120);
        builder.Property(subscription => subscription.PaidAmount).HasPrecision(18, 2);
        builder.Property(subscription => subscription.Currency).HasMaxLength(3);
        builder.Property(subscription => subscription.CreatedAt).IsRequired();

        builder.HasIndex(subscription => new { subscription.UserAccountId, subscription.Status });
        builder.HasIndex(subscription => subscription.EndsAt);

        builder
            .HasOne(subscription => subscription.UserAccount)
            .WithMany(account => account.Subscriptions)
            .HasForeignKey(subscription => subscription.UserAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
