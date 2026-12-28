using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Enchufe.Infrastructure;

/// <summary>
/// Solo la usa <c>dotnet ef</c> para generar migraciones sin arrancar la API. No se conecta a ninguna base de datos.
/// </summary>
internal sealed class EnchufeDbContextFactory : IDesignTimeDbContextFactory<EnchufeDbContext>
{
    public EnchufeDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<EnchufeDbContext>().UseNpgsql().Options);
}
