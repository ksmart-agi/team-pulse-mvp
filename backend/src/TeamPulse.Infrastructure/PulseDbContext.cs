using Microsoft.EntityFrameworkCore;
using TeamPulse.Domain;

namespace TeamPulse.Infrastructure;

public sealed class PulseDbContext : DbContext
{
    public PulseDbContext(DbContextOptions<PulseDbContext> options) : base(options) { }

    public DbSet<PulseEntry> PulseEntries => Set<PulseEntry>();
    public DbSet<PulseCategory> PulseCategories => Set<PulseCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PulseCategory>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<PulseEntry>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Score).IsRequired();
            b.Property(x => x.Comment).HasMaxLength(500);
            b.Property(x => x.CreatedAt).IsRequired();
            b.HasOne<PulseCategory>()
                .WithMany()
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
