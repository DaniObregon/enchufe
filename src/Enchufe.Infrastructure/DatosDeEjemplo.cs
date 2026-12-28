using Enchufe.Domain;
using Microsoft.EntityFrameworkCore;

namespace Enchufe.Infrastructure;

internal static class DatosDeEjemplo
{
    public static void Agregar(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estacion>().HasData(
            new Estacion { Id = 1, Nombre = "Castelldefels Playa", Direccion = "Passeig Marítim, 100, Castelldefels", Latitud = 41.2656, Longitud = 1.9756 },
            new Estacion { Id = 2, Nombre = "Barcelona Sants", Direccion = "Carrer de Sants, 50, Barcelona", Latitud = 41.3757, Longitud = 2.1410 },
            new Estacion { Id = 3, Nombre = "Barcelona Glòries", Direccion = "Avinguda Diagonal, 210, Barcelona", Latitud = 41.4045, Longitud = 2.1890 });

        modelBuilder.Entity<Cargador>().HasData(
            new Cargador { Id = 1, EstacionId = 1, Nombre = "C1", PotenciaKw = 22m, CentimosPorKwh = 45 },
            new Cargador { Id = 2, EstacionId = 1, Nombre = "C2", PotenciaKw = 50m, CentimosPorKwh = 59 },
            new Cargador { Id = 3, EstacionId = 1, Nombre = "C3", PotenciaKw = 7.4m, CentimosPorKwh = 39 },
            new Cargador { Id = 4, EstacionId = 2, Nombre = "C1", PotenciaKw = 22m, CentimosPorKwh = 45 },
            new Cargador { Id = 5, EstacionId = 2, Nombre = "C2", PotenciaKw = 7.4m, CentimosPorKwh = 39, Estado = EstadoCargador.Averiado },
            new Cargador { Id = 6, EstacionId = 3, Nombre = "C1", PotenciaKw = 50m, CentimosPorKwh = 59 });
    }
}
