using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Carrito;

/// <summary>
/// La cesta del visitante, guardada en la sesión.
/// Los tres movimientos (añadir, quitar y vaciar) cierran con el patrón
/// Post-Redirect-Get: el POST devuelve 302 y el mensaje viaja en TempData.
/// </summary>
/// <param name="cart">Cesta del visitante.</param>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="logger">Logger de la página.</param>
public sealed class IndexModel(
    ICartService cart,
    IFunkoService servicio,
    ILogger<IndexModel> logger) : PageModel
{
    /// <summary>Líneas de la cesta, para pintarlas.</summary>
    public IReadOnlyList<LineaCarrito> Lineas => cart.Lineas;

    /// <summary>Resumen de la cesta (unidades y total).</summary>
    public ResumenCarrito Resumen => cart.Resumen();

    /// <summary>Pinta la cesta.</summary>
    public void OnGet() { }

    /// <summary>
    /// Añade un funko a la cesta; si ya estaba, sube la cantidad de su línea.
    /// </summary>
    /// <param name="id">Identificador del funko.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Redirección a la cesta con el aviso en TempData.</returns>
    public async Task<IActionResult> OnPostAnadirAsync(long id, CancellationToken ct = default)
    {
        var funko = await servicio.GetByIdAsync(id, ct);

        if (funko is null)
        {
            TempData["Error"] = "No se ha encontrado el Funko que quieres añadir.";
            return RedirectToPage();
        }

        cart.Anadir(funko);
        logger.LogInformation("Funko {Id} añadido al carrito", id);

        // El aviso "funko añadido" cruza el redirect en TempData y se borra al leerse.
        TempData["Success"] = "Funko añadido al carrito.";
        return RedirectToPage();
    }

    /// <summary>Quita la línea de un funko de la cesta.</summary>
    /// <param name="id">Identificador del funko.</param>
    /// <returns>Redirección a la cesta con el aviso en TempData.</returns>
    public IActionResult OnPostQuitarAsync(long id)
    {
        cart.Quitar(id);
        TempData["Success"] = "Funko quitado del carrito.";
        return RedirectToPage();
    }

    /// <summary>Vacía la cesta entera.</summary>
    /// <returns>Redirección a la cesta con el aviso en TempData.</returns>
    public IActionResult OnPostVaciarAsync()
    {
        cart.Vaciar();
        TempData["Success"] = "Carrito vaciado.";
        return RedirectToPage();
    }
}
