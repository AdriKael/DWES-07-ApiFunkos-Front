using System.Globalization;

namespace FunkoApp.Shared.Services.Localization;

/// <summary>
/// Convierte importes cuyo valor original está almacenado en euros y los formatea
/// para la moneda asociada al idioma actual. Los tipos de cambio son manuales y
/// orientativos: deben actualizarse cuando se quiera reflejar otra cotización.
/// </summary>
public static class CurrencyConverter
{
    // Tipos de cambio de demostración: 1 EUR equivale a estas cantidades.
    // Actualizar manualmente cuando se quiera cambiar la cotización utilizada.
    public const decimal EuroToUsDollar = 1.08m;
    public const decimal EuroToYen = 160.00m;

    /// <summary>Convierte un importe en euros según la cultura solicitada.</summary>
    public static decimal ConvertFromEuro(decimal amountInEuro, string? cultureName = null)
    {
        var culture = cultureName ?? CultureInfo.CurrentUICulture.Name;

        return culture switch
        {
            "en-US" => decimal.Round(amountInEuro * EuroToUsDollar, 2, MidpointRounding.AwayFromZero),
            "ja-JP" => decimal.Round(amountInEuro * EuroToYen, 0, MidpointRounding.AwayFromZero),
            _ => decimal.Round(amountInEuro, 2, MidpointRounding.AwayFromZero)
        };
    }

    /// <summary>Convierte y muestra el importe con el símbolo y formato de su moneda.</summary>
    public static string Format(decimal amountInEuro, string? cultureName = null)
    {
        var culture = cultureName ?? CultureInfo.CurrentUICulture.Name;

        var (currencyCulture, currencyCode) = culture switch
        {
            "en-US" => (CultureInfo.GetCultureInfo("en-US"), "USD"),
            "ja-JP" => (CultureInfo.GetCultureInfo("ja-JP"), "JPY"),
            _ => (CultureInfo.GetCultureInfo("es-ES"), "EUR")
        };

        var convertedAmount = ConvertFromEuro(amountInEuro, culture);
        var numberFormat = (NumberFormatInfo)currencyCulture.NumberFormat.Clone();
        numberFormat.CurrencySymbol = currencyCode switch
        {
            "USD" => "$",
            "JPY" => "¥",
            _ => "€"
        };
        numberFormat.CurrencyDecimalDigits = currencyCode == "JPY" ? 0 : 2;

        return convertedAmount.ToString("C", numberFormat);
    }
}
