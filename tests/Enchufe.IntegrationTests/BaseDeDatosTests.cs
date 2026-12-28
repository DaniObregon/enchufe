using Enchufe.Domain;
using Enchufe.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Enchufe.IntegrationTests;

public class BaseDeDatosTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task La_migracion_crea_las_tablas_con_los_datos_de_ejemplo()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EnchufeDbContext>();

        var playa = await db.Estaciones.Include(e => e.Cargadores).SingleAsync(e => e.Nombre == "Castelldefels Playa");

        Assert.Equal(3, playa.Cargadores.Count);
        Assert.Contains(playa.Cargadores, c => c is { Nombre: "C1", PotenciaKw: 22m, CentimosPorKwh: 45, Estado: EstadoCargador.Libre });
    }

    [Fact]
    public async Task No_admite_dos_cargadores_con_el_mismo_nombre_en_una_estacion()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<EnchufeDbContext>();
        db.Cargadores.Add(new Cargador { EstacionId = 1, Nombre = "C1" });

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        var postgres = Assert.IsType<PostgresException>(error.InnerException);
        Assert.Equal("IX_Cargadores_EstacionId_Nombre", postgres.ConstraintName);
    }
}
