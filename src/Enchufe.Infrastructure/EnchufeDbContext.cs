using Enchufe.Domain;
using Microsoft.EntityFrameworkCore;

namespace Enchufe.Infrastructure;

public class EnchufeDbContext(DbContextOptions<EnchufeDbContext> options) : DbContext(options)
{
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<Charger> Chargers => Set<Charger>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Station>(station =>
        {
            station.Property(e => e.Name).HasMaxLength(100);
            station.Property(e => e.Address).HasMaxLength(200);
            station.HasMany(e => e.Chargers).WithOne().HasForeignKey(c => c.StationId);
        });

        modelBuilder.Entity<Charger>(charger =>
        {
            charger.Property(c => c.Name).HasMaxLength(50);
            charger.Property(c => c.PowerKw).HasPrecision(5, 1);
            charger.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            charger.HasIndex(c => new { c.StationId, c.Name }).IsUnique();
        });

        SampleData.Add(modelBuilder);
    }
}
