using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> builder)
    {
        builder.ToTable("support_tickets");
        builder.HasKey(ticket => ticket.Id);

        builder.Property(ticket => ticket.Subject).HasMaxLength(180).IsRequired();
        builder.Property(ticket => ticket.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(ticket => ticket.CreatedAt).IsRequired();

        builder.HasIndex(ticket => new { ticket.UserAccountId, ticket.Status });
        builder.HasIndex(ticket => ticket.DeviceId);

        builder
            .HasOne(ticket => ticket.UserAccount)
            .WithMany(account => account.SupportTickets)
            .HasForeignKey(ticket => ticket.UserAccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(ticket => ticket.Device)
            .WithMany()
            .HasForeignKey(ticket => ticket.DeviceId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
