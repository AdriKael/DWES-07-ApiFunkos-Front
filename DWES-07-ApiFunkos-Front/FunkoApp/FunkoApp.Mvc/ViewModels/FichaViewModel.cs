using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Services.Localization;

namespace FunkoApp.Mvc.ViewModels;

/// <summary>
/// ViewModel de la ficha de un funko: el funko más lo que la vista necesita calcular.
/// El precio con IVA se calcula aquí (POO de verdad): la vista solo pinta el resultado,
/// igual que la tarjeta del listado con su función local.
/// </summary>
/// <param name="Funko">Funko cuya ficha se pinta.</param>
/// <param name="Vistas">Vistas acumuladas del funko, contando esta.</param>
public record FichaViewModel(FunkoDto Funko, int Vistas)
{
    /// <summary>Precio final con IVA, ya formateado para la vista.</summary>
    public string PrecioConIva => CurrencyConverter.Format(Funko.PrecioFinal);

    /// <summary>Título de la ficha.</summary>
    public string Titulo => $"Ficha de {Funko.Nombre}";
}
