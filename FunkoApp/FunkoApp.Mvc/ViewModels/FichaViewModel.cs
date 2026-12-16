using FunkoApp.Shared.Dtos;
<<<<<<< HEAD
=======
using FunkoApp.Shared.Services.Localization;
>>>>>>> dev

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
<<<<<<< HEAD
    public string PrecioConIva => Funko.PrecioFinal.ToString("C");
=======
    public string PrecioConIva => CurrencyConverter.Format(Funko.PrecioFinal);
>>>>>>> dev

    /// <summary>Título de la ficha.</summary>
    public string Titulo => $"Ficha de {Funko.Nombre}";
}
