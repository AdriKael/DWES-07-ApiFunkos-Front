using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Services.Localization;

namespace FunkoApp.Mvc.ViewModels;

/// <summary>
/// ViewModel de la ficha de un funko: el funko más lo que la vista necesita calcular.
/// El precio con IVA llega ya calculado del servicio de precios (con su caché en memoria,
/// tarea 13) y aquí se formatea para la moneda activa (POO de verdad): la vista solo
/// pinta el resultado, igual que la tarjeta del listado con su función local.
/// </summary>
/// <param name="Funko">Funko cuya ficha se pinta.</param>
/// <param name="Vistas">Vistas acumuladas del funko, contando esta.</param>
/// <param name="Precio">Precio con IVA del funko, ya calculado por el servicio de precios.</param>
/// <param name="LineaPrecios">Línea de contadores del servicio de precios (peticiones y cálculos).</param>
public record FichaViewModel(FunkoDto Funko, int Vistas, decimal Precio, string LineaPrecios)
{
    /// <summary>Precio final con IVA, ya formateado para la vista.</summary>
    public string PrecioConIva => CurrencyConverter.Format(Precio);

    /// <summary>Título de la ficha.</summary>
    public string Titulo => $"Ficha de {Funko.Nombre}";
}
