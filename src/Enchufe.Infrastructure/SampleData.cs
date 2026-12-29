using Enchufe.Domain;
using Microsoft.EntityFrameworkCore;

namespace Enchufe.Infrastructure;

internal static class SampleData
{
    public static void Add(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Station>().HasData(
            new Station { Id = 1, Name = "Castelldefels Playa", Address = "Passeig Marítim, 100, Castelldefels", Latitude = 41.2656, Longitude = 1.9756 },
            new Station { Id = 2, Name = "Barcelona Sants", Address = "Carrer de Sants, 50, Barcelona", Latitude = 41.3757, Longitude = 2.1410 },
            new Station { Id = 3, Name = "Barcelona Glòries", Address = "Avinguda Diagonal, 210, Barcelona", Latitude = 41.4045, Longitude = 2.1890 });

        modelBuilder.Entity<Charger>().HasData(
            new Charger { Id = 1, StationId = 1, Name = "C1", PowerKw = 22m, CentsPerKwh = 45 },
            new Charger { Id = 2, StationId = 1, Name = "C2", PowerKw = 50m, CentsPerKwh = 59 },
            new Charger { Id = 3, StationId = 1, Name = "C3", PowerKw = 7.4m, CentsPerKwh = 39 },
            new Charger { Id = 4, StationId = 2, Name = "C1", PowerKw = 22m, CentsPerKwh = 45 },
            new Charger { Id = 5, StationId = 2, Name = "C2", PowerKw = 7.4m, CentsPerKwh = 39, Status = ChargerStatus.OutOfOrder },
            new Charger { Id = 6, StationId = 3, Name = "C1", PowerKw = 50m, CentsPerKwh = 59 });
    }
}
