using FluentAssertions;
using FunkoApp.Shared.Services.Localization;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Services.Localization;

[TestFixture]
[Category("Unit")]
public class CurrencyConverterTests
{
    [Test]
    public void ConvertFromEuro_Espanol_MantieneElImporteEnEuros()
    {
        CurrencyConverter.ConvertFromEuro(19.99m, "es-ES").Should().Be(19.99m);
    }

    [Test]
    public void ConvertFromEuro_Ingles_ConvierteAEurosPorDolar()
    {
        CurrencyConverter.ConvertFromEuro(100m, "en-US").Should().Be(108m);
    }

    [Test]
    public void ConvertFromEuro_Japones_ConvierteDeEurosAYenesYRedondeaSinDecimales()
    {
        CurrencyConverter.ConvertFromEuro(19.99m, "ja-JP").Should().Be(3198m);
    }

    [Test]
    public void ConvertFromEuro_CulturaDesconocida_UsaEuros()
    {
        CurrencyConverter.ConvertFromEuro(19.99m, "fr-FR").Should().Be(19.99m);
    }

    [TestCase("en-US", "$" )]
    [TestCase("ja-JP", "¥") ]
    [TestCase("es-ES", "€") ]
    public void Format_UtilizaElSimboloDeLaMoneda(string culture, string symbol)
    {
        CurrencyConverter.Format(19.99m, culture).Should().Contain(symbol);
    }
}
