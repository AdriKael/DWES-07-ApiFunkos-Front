using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.Mvc;

namespace FunkoApp.Mvc.ViewComponents;

/// <summary>
/// Componente de vista: el resumen del carrito.
/// Es el mismo componente que en la visión Razor Pages: vive en ViewComponents/ y
/// su vista en Views/Shared/Components/ResumenCarrito/Default.cshtml.
/// El nombre de la carpeta es el del componente sin el sufijo "ViewComponent".
/// Se invoca desde cualquier página con <c><vc:resumen-carrito /></c>.
/// El layout lo pinta en cada petición: el resumen se recalcula desde la sesión.
/// </summary>
/// <param name="cart">Cesta del visitante, guardada en la sesión.</param>
public class ResumenCarritoViewComponent(ICartService cart) : ViewComponent
{
    /// <summary>
    /// Monta el resumen y devuelve su vista por defecto.
    /// </summary>
    /// <returns>Vista del componente con el resumen ya calculado.</returns>
    public IViewComponentResult Invoke() => View(cart.Resumen());
}
