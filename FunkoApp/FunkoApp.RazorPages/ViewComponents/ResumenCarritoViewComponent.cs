using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.Mvc;

namespace FunkoApp.RazorPages.ViewComponents;

/// <summary>
/// Componente de vista: el resumen del carrito.
/// Vive en ViewComponents/ y su vista en Pages/Shared/Components/ResumenCarrito/Default.cshtml.
/// El nombre de la carpeta es el del componente sin el sufijo "ViewComponent".
/// Se invoca desde cualquier página con <c><vc:resumen-carrito /></c>,
/// que es la versión declarativa de llamarlo a mano con @await Component.InvokeAsync(...).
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
