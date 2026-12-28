namespace Enchufe.Domain;

public static class CalculadoraImporte
{
    /// <summary>
    /// Importe a cobrar en céntimos, redondeado al céntimo más cercano.
    /// Nunca supera el máximo reservado en la tarjeta.
    /// </summary>
    public static long Calcular(decimal kWh, long centimosPorKwh, long maximoCentimos)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(kWh);
        ArgumentOutOfRangeException.ThrowIfNegative(centimosPorKwh);
        ArgumentOutOfRangeException.ThrowIfNegative(maximoCentimos);

        var importe = Math.Round(kWh * centimosPorKwh, MidpointRounding.AwayFromZero);

        return (long)Math.Min(importe, maximoCentimos);
    }
}
