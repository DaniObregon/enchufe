using Enchufe.Domain;
using Enchufe.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Enchufe.IntegrationTests;

public class DatabaseTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Migrations_create_the_tables_with_sample_data()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EnchufeDbContext>();

        var playa = await db.Stations.Include(e => e.Chargers).SingleAsync(e => e.Name == "Castelldefels Playa");

        Assert.Equal(3, playa.Chargers.Count);
        Assert.Contains(playa.Chargers, c => c is { Name: "C1", PowerKw: 22m, CentsPerKwh: 45, Status: ChargerStatus.Available });
    }

    [Fact]
    public async Task Rejects_two_chargers_with_the_same_name_in_a_station()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EnchufeDbContext>();
        db.Chargers.Add(new Charger { StationId = 1, Name = "C1" });

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        var postgres = Assert.IsType<PostgresException>(error.InnerException);
        Assert.Equal("IX_Chargers_StationId_Name", postgres.ConstraintName);
    }
}
