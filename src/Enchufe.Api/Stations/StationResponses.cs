using System.Linq.Expressions;
using Enchufe.Domain;

namespace Enchufe.Api.Stations;

public record StationSummary(
    int Id, string Name, string Address, double Latitude, double Longitude, int AvailableChargers, int TotalChargers)
{
    internal static readonly Expression<Func<Station, StationSummary>> FromStation = e => new StationSummary(
        e.Id, e.Name, e.Address, e.Latitude, e.Longitude,
        e.Chargers.Count(c => c.Status == ChargerStatus.Available),
        e.Chargers.Count);
}

public record StationDetail(
    int Id, string Name, string Address, double Latitude, double Longitude, IEnumerable<ChargerResponse> Chargers)
{
    internal static readonly Expression<Func<Station, StationDetail>> FromStation = e => new StationDetail(
        e.Id, e.Name, e.Address, e.Latitude, e.Longitude,
        e.Chargers
            .OrderBy(c => c.Name)
            .Select(c => new ChargerResponse(c.Id, c.Name, c.PowerKw, c.CentsPerKwh, c.Status))
            .ToList());
}

public record ChargerResponse(int Id, string Name, decimal PowerKw, long CentsPerKwh, ChargerStatus Status);
