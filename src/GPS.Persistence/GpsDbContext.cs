using GPS.Domain.Common;
using GPS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GPS.Persistence;

public sealed class GpsDbContext(DbContextOptions<GpsDbContext> options) : DbContext(options)
{
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<LocationPoint> LocationPoints => Set<LocationPoint>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<SupportTicketMessage> SupportTicketMessages => Set<SupportTicketMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GpsDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        TouchAuditableEntities();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        TouchAuditableEntities();
        return base.SaveChanges();
    }

    private void TouchAuditableEntities()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                continue;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}
