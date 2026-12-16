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
<<<<<<< HEAD
    IFunkoService servicio,
=======
    ICatalogoService servicio,
>>>>>>> dev
    ILogger<IndexModel> logger) : PageModel
{
    /// <summary>Líneas de la cesta, para pintarlas.</summary>
    public IReadOnlyList<LineaCarrito> Lineas => cart.Lineas;

    /// <summary>Resumen de la cesta (unidades y total).</summary>
    public ResumenCarrito Resumen => cart.Resumen();

    /// <summary>Pinta la cesta.</summary>
<<<<<<< HEAD
    public void OnGet() { }
=======
    public void OnGet()
    {
    }
>>>>>>> dev

    /// <summary>
    /// Añade un funko a la cesta; si ya estaba, sube la cantidad de su línea.
    /// Comprar es de quien se ha identificado: el botón lo ve todo el mundo, pero
    /// sin identidad este handler redirige al acceso en lugar de añadir nada.
    /// La comprobación vive aquí y no en un atributo porque, en Razor Pages, el
    /// [Authorize] se aplica a la página entera (así lo prescribe el apartado 19) y
    /// la cesta se puede seguir mirando sin identificarse.
    /// </summary>
    /// <param name="id">Identificador del funko.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Redirección a la cesta con el aviso en TempData, o al acceso.</returns>
    public async Task<IActionResult> OnPostAnadirAsync(long id, CancellationToken ct = default)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }

<<<<<<< HEAD
        var funko = await servicio.GetByIdAsync(id, ct);
=======
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
>>>>>>> dev

        if (funko is null)
        {
            TempData["Error"] = "No se ha encontrado el Funko que quieres añadir.";
            return RedirectToPage();
        }

        if (!cart.Anadir(funko))
        {
            TempData["Error"] = "No hay más unidades disponibles de este Funko.";
            return RedirectToPage();
        }
        logger.LogInformation("Funko {Id} añadido al carrito", id);

        // El aviso "funko añadido" cruza el redirect en TempData y se borra al leerse.
        TempData["Success"] = "Funko añadido al carrito.";
        return RedirectToPage();
    }


    public async Task<IActionResult> OnPostAumentarAsync(long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var funko = await servicio.GetByIdAsync(id, ct);
        if (funko is null || !cart.Anadir(funko)) TempData["Error"] = "No hay stock suficiente para añadir otra unidad.";
=======
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToPage("/Account/Login");
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
        if (funko is null || !cart.Anadir(funko))
            TempData["Error"] = "No hay stock suficiente para añadir otra unidad.";
>>>>>>> dev
        return RedirectToPage();
    }

    public IActionResult OnPostReducirAsync(long id)
    {
        cart.Reducir(id);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostComprarAsync(CancellationToken ct = default)
    {
<<<<<<< HEAD
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var lineas = cart.Lineas;
        if (lineas.Count == 0) { TempData["Error"] = "El carrito está vacío."; return RedirectToPage(); }
=======
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToPage("/Account/Login");
        var lineas = cart.Lineas;
        if (lineas.Count == 0)
        {
            TempData["Error"] = "El carrito está vacío.";
            return RedirectToPage();
        }
>>>>>>> dev
        if (!await servicio.ComprarAsync(lineas, ct))
        {
            TempData["Error"] = "No se pudo completar la compra: revisa el stock disponible.";
            return RedirectToPage();
        }
        cart.Vaciar();
        TempData["Success"] = "Compra realizada correctamente. ¡Gracias!";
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
