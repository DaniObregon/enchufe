using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Enchufe.IntegrationTests;

public class EstacionesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _api = factory.CreateClient();

    [Fact]
    public async Task Lista_las_estaciones_con_sus_cargadores_libres()
    {
        var estaciones = await _api.GetFromJsonAsync<JsonElement>("/estaciones");

        Assert.Equal(3, estaciones.GetArrayLength());
        var sants = estaciones.EnumerateArray().Single(e => e.GetProperty("nombre").GetString() == "Barcelona Sants");
        Assert.Equal(1, sants.GetProperty("cargadoresLibres").GetInt32());
        Assert.Equal(2, sants.GetProperty("cargadoresTotales").GetInt32());
    }

    [Fact]
    public async Task Devuelve_una_estacion_con_el_detalle_de_sus_cargadores()
    {
        var estacion = await _api.GetFromJsonAsync<JsonElement>("/estaciones/2");

        var averiado = estacion.GetProperty("cargadores")[1];
        Assert.Equal("C2", averiado.GetProperty("nombre").GetString());
        Assert.Equal(7.4m, averiado.GetProperty("potenciaKw").GetDecimal());
        Assert.Equal(39, averiado.GetProperty("centimosPorKwh").GetInt64());
        Assert.Equal("Averiado", averiado.GetProperty("estado").GetString());
    }

    [Fact]
    public async Task Responde_404_si_la_estacion_no_existe()
    {
        var response = await _api.GetAsync("/estaciones/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
