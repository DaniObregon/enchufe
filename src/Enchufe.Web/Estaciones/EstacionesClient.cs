namespace Enchufe.Web.Estaciones;

/// <summary>Habla con la API de estaciones por HTTP.</summary>
public class EstacionesClient(HttpClient http)
{
    public async Task<List<EstacionResumen>> ListarAsync() =>
        await http.GetFromJsonAsync<List<EstacionResumen>>("/estaciones") ?? [];

    public Task<EstacionDetalle?> ObtenerAsync(int id) =>
        http.GetFromJsonAsync<EstacionDetalle>($"/estaciones/{id}");
}

public record EstacionResumen(int Id, string Nombre, string Direccion, int CargadoresLibres, int CargadoresTotales);

public record EstacionDetalle(int Id, List<Cargador> Cargadores);

public record Cargador(int Id, string Nombre, decimal PotenciaKw, long CentimosPorKwh, string Estado);
