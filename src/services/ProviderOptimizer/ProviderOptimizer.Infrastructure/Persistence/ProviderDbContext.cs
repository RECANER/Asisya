using Asisya.ProviderOptimizer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Asisya.ProviderOptimizer.Infrastructure.Persistence;

public class ProviderDbContext : DbContext
{
    public ProviderDbContext(DbContextOptions<ProviderDbContext> options) : base(options) { }

    public DbSet<Provider> Providers => Set<Provider>();
    public DbSet<AssistanceCase> AssistanceCases => Set<AssistanceCase>();
    public DbSet<CaseStatusLog> CaseStatusLogs => Set<CaseStatusLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Provider>(builder =>
        {
            builder.ToTable("providers");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Phone)
                .HasMaxLength(50);

            builder.Property(p => p.ServiceType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Latitude)
                .IsRequired();

            builder.Property(p => p.Longitude)
                .IsRequired();

            builder.Property(p => p.IsAvailable)
                .IsRequired();

            builder.Property(p => p.Rating)
                .IsRequired();

            // Use PostgreSQL xmin for optimistic concurrency token
            builder.Property(p => p.RowVersion)
                .IsRowVersion();

            builder.HasIndex(p => new { p.ServiceType, p.IsAvailable });
        });

        modelBuilder.Entity<AssistanceCase>(builder =>
        {
            builder.ToTable("assistance_cases");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CaseNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.AssistanceRequestId)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.ServiceType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasOne(c => c.Provider)
                .WithMany()
                .HasForeignKey(c => c.ProviderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.StatusLogs)
                .WithOne()
                .HasForeignKey(l => l.CaseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CaseStatusLog>(builder =>
        {
            builder.ToTable("case_status_logs");
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Status)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.Notes)
                .HasMaxLength(255);
        });
    }
}
