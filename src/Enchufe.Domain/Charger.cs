namespace Enchufe.Domain;

public class Charger
{
    public int Id { get; init; }
    public int StationId { get; init; }
    public required string Name { get; set; }
    public decimal PowerKw { get; set; }
    public long CentsPerKwh { get; set; }
    public ChargerStatus Status { get; set; } = ChargerStatus.Available;
}

public enum ChargerStatus
{
    Available,
    Charging,
    OutOfOrder
}
