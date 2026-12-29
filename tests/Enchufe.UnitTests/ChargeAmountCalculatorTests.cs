using System.Globalization;
using Enchufe.Domain;

namespace Enchufe.UnitTests;

public class ChargeAmountCalculatorTests
{
    private const long MaxCents = 3000;

    [Theory]
    [InlineData("0", 45, 0)]
    [InlineData("27.56", 45, 1240)]  // 1240.2 cents: rounds down
    [InlineData("0.5", 45, 23)]      // 22.5 cents: half a cent rounds up
    [InlineData("100", 45, 3000)]    // 45 €: capped at the authorized maximum
    public void Calculates_the_amount_in_cents(string kWh, long centsPerKwh, long expected)
    {
        var consumed = decimal.Parse(kWh, CultureInfo.InvariantCulture);

        Assert.Equal(expected, ChargeAmountCalculator.Calculate(consumed, centsPerKwh, MaxCents));
    }

    [Fact]
    public void Rejects_negative_consumption()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ChargeAmountCalculator.Calculate(-1m, 45, MaxCents));
    }
}
