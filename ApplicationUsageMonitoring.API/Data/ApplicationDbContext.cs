using ApplicationUsageMonitoring.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ApplicationUsageMonitoring.API.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Application> Applications => Set<Application>();

    public DbSet<ApplicationUsage> ApplicationUsages
        => Set<ApplicationUsage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Application>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(500);

            entity.Property(x => x.ServerType)
                .HasMaxLength(20)
                .IsRequired();
        });

        modelBuilder.Entity<ApplicationUsage>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .HasMaxLength(100);

            entity.Property(x => x.SystemIdentifier)
                .HasMaxLength(100);

            entity.Property(x => x.RequestPath)
                .HasMaxLength(500);

            entity.Property(x => x.HttpMethod)
                .HasMaxLength(10);

            entity.Property(x => x.SourceRecordId)
                .HasMaxLength(200)
                .IsRequired();

            entity.HasIndex(x => x.SourceRecordId)
                .IsUnique();

            entity.HasIndex(x => new
            {
                x.ApplicationId,
                x.AccessTime
            });

            entity.HasOne(x => x.Application)
                .WithMany(x => x.ApplicationUsages)
                .HasForeignKey(x => x.ApplicationId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
