namespace Enchufe.Domain;

public class Cargador
{
    public int Id { get; init; }
    public int EstacionId { get; init; }
    public required string Nombre { get; set; }
    public decimal PotenciaKw { get; set; }
    public long CentimosPorKwh { get; set; }
    public EstadoCargador Estado { get; set; } = EstadoCargador.Libre;
}

public enum EstadoCargador
{
    Libre,
    Cargando,
    Averiado
}
