namespace Enchufe.Domain;

public static class ChargeAmountCalculator
{
    /// <summary>
    /// Amount to charge in cents, rounded to the nearest cent.
    /// Never exceeds the maximum authorized on the card.
    /// </summary>
    public static long Calculate(decimal kWh, long centsPerKwh, long maxCents)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(kWh);
        ArgumentOutOfRangeException.ThrowIfNegative(centsPerKwh);
        ArgumentOutOfRangeException.ThrowIfNegative(maxCents);

        var amount = Math.Round(kWh * centsPerKwh, MidpointRounding.AwayFromZero);

        return (long)Math.Min(amount, maxCents);
    }
}
