using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Enchufe.Infrastructure;

/// <summary>
/// Used only by <c>dotnet ef</c> to generate migrations without starting the API. It never connects to a database.
/// </summary>
internal sealed class EnchufeDbContextFactory : IDesignTimeDbContextFactory<EnchufeDbContext>
{
    public EnchufeDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<EnchufeDbContext>().UseNpgsql().Options);
}
