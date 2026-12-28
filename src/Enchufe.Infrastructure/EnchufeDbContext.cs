using Enchufe.Domain;
using Microsoft.EntityFrameworkCore;

namespace Enchufe.Infrastructure;

public class EnchufeDbContext(DbContextOptions<EnchufeDbContext> options) : DbContext(options)
{
    public DbSet<Estacion> Estaciones => Set<Estacion>();
    public DbSet<Cargador> Cargadores => Set<Cargador>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estacion>(estacion =>
        {
            estacion.Property(e => e.Nombre).HasMaxLength(100);
            estacion.Property(e => e.Direccion).HasMaxLength(200);
            estacion.HasMany(e => e.Cargadores).WithOne().HasForeignKey(c => c.EstacionId);
        });

        modelBuilder.Entity<Cargador>(cargador =>
        {
            cargador.Property(c => c.Nombre).HasMaxLength(50);
            cargador.Property(c => c.PotenciaKw).HasPrecision(5, 1);
            cargador.Property(c => c.Estado).HasConversion<string>().HasMaxLength(20);
            cargador.HasIndex(c => new { c.EstacionId, c.Nombre }).IsUnique();
        });

        DatosDeEjemplo.Agregar(modelBuilder);
    }
}
