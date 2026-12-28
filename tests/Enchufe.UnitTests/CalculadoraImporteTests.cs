using System.Globalization;
using Enchufe.Domain;

namespace Enchufe.UnitTests;

public class CalculadoraImporteTests
{
    private const long Maximo = 3000;

    [Theory]
    [InlineData("0", 45, 0)]
    [InlineData("27.56", 45, 1240)]  // 1240,2 céntimos: redondea hacia abajo
    [InlineData("0.5", 45, 23)]      // 22,5 céntimos: el medio céntimo sube
    [InlineData("100", 45, 3000)]    // 45 €: se queda en el máximo reservado
    public void Calcula_el_importe_en_centimos(string kWh, long precio, long esperado)
    {
        var consumo = decimal.Parse(kWh, CultureInfo.InvariantCulture);

        Assert.Equal(esperado, CalculadoraImporte.Calcular(consumo, precio, Maximo));
    }

    [Fact]
    public void Rechaza_un_consumo_negativo()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CalculadoraImporte.Calcular(-1m, 45, Maximo));
    }
}
