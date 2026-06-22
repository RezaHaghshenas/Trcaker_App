using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GPS.Persistence.Configurations;

internal sealed class SupportTicketMessageConfiguration : IEntityTypeConfiguration<SupportTicketMessage>
{
    public void Configure(EntityTypeBuilder<SupportTicketMessage> builder)
    {
        builder.ToTable("support_ticket_messages");
        builder.HasKey(message => message.Id);

        builder.Property(message => message.Body).HasMaxLength(4000).IsRequired();
        builder.Property(message => message.CreatedAt).IsRequired();

        builder.HasIndex(message => new { message.SupportTicketId, message.CreatedAt });

        builder
            .HasOne(message => message.SupportTicket)
            .WithMany(ticket => ticket.Messages)
            .HasForeignKey(message => message.SupportTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(message => message.UserAccount)
            .WithMany()
            .HasForeignKey(message => message.UserAccountId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
