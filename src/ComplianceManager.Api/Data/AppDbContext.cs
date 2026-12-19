using System.Text.Json;
using ComplianceManager.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace ComplianceManager.Api.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Obligation> Obligations => Set<Obligation>();
    public DbSet<ObligationAttachment> ObligationAttachments => Set<ObligationAttachment>();

    public DbSet<RecurringObligation> RecurringObligations => Set<RecurringObligation>();

    public DbSet<ActivityHistory> ActivityHistory => Set<ActivityHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Obligation>()
            .HasMany(o => o.Attachments)
            .WithOne()
            .HasForeignKey(a => a.ObligationId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<RecurringObligation>()
            .HasMany(r => r.Obligations)
            .WithOne()
            .HasForeignKey(o => o.RecurringObligationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RecurringObligation>()
            .HasMany(r => r.Attachments)
            .WithOne()
            .HasForeignKey(a => a.RecurringObligationId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ActivityHistory>()
            .Property(x => x.Changes)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<ActivityChange>>(
                    v,
                    (JsonSerializerOptions?)null
                ) ?? new List<ActivityChange>()
            );

    }

}

















