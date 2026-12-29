using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Enchufe.IntegrationTests;

public class StationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _api = factory.CreateClient();

    [Fact]
    public async Task Lists_stations_with_their_available_chargers()
    {
        var stations = await _api.GetFromJsonAsync<JsonElement>("/stations");

        Assert.Equal(3, stations.GetArrayLength());
        var sants = stations.EnumerateArray().Single(e => e.GetProperty("name").GetString() == "Barcelona Sants");
        Assert.Equal(1, sants.GetProperty("availableChargers").GetInt32());
        Assert.Equal(2, sants.GetProperty("totalChargers").GetInt32());
    }

    [Fact]
    public async Task Returns_a_station_with_its_chargers()
    {
        var station = await _api.GetFromJsonAsync<JsonElement>("/stations/2");

        var outOfOrder = station.GetProperty("chargers")[1];
        Assert.Equal("C2", outOfOrder.GetProperty("name").GetString());
        Assert.Equal(7.4m, outOfOrder.GetProperty("powerKw").GetDecimal());
        Assert.Equal(39, outOfOrder.GetProperty("centsPerKwh").GetInt64());
        Assert.Equal("OutOfOrder", outOfOrder.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Returns_404_for_an_unknown_station()
    {
        var response = await _api.GetAsync("/stations/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
