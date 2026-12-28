namespace Enchufe.Domain;

public class Estacion
{
    public int Id { get; init; }
    public required string Nombre { get; set; }
    public required string Direccion { get; set; }
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public List<Cargador> Cargadores { get; } = [];
}
