namespace Enchufe.Web.Stations;

/// <summary>Calls the stations API over HTTP.</summary>
public class StationsClient(HttpClient http)
{
    public async Task<List<StationSummary>> ListAsync() =>
        await http.GetFromJsonAsync<List<StationSummary>>("/stations") ?? [];

    public Task<StationDetail?> GetAsync(int id) =>
        http.GetFromJsonAsync<StationDetail>($"/stations/{id}");
}

public record StationSummary(int Id, string Name, string Address, int AvailableChargers, int TotalChargers);

public record StationDetail(int Id, List<Charger> Chargers);

public record Charger(int Id, string Name, decimal PowerKw, long CentsPerKwh, string Status);
