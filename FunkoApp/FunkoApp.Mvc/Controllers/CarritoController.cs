using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FunkoApp.Mvc.Controllers;

/// <summary>
/// La cesta del visitante, guardada en la sesión (visión MVC).
/// Los tres movimientos (añadir, quitar y vaciar) cierran con el patrón
/// Post-Redirect-Get: el POST devuelve 302 y el mensaje viaja en TempData.
/// Equivale a la página Pages/Carrito/Index de la visión Razor Pages.
/// </summary>
/// <param name="cart">Cesta del visitante.</param>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="logger">Logger del controlador.</param>
public class CarritoController(
    ICartService cart,
<<<<<<< HEAD
    IFunkoService servicio,
=======
    ICatalogoService servicio,
>>>>>>> dev
    ILogger<CarritoController> logger) : Controller
{
    /// <summary>La cesta, con sus líneas y su resumen.</summary>
    /// <returns>La vista Carrito/Index.</returns>
    public IActionResult Index() => View((cart.Lineas, cart.Resumen()));

    /// <summary>
    /// Añade un funko a la cesta; si ya estaba, sube la cantidad de su línea.
    /// Comprar es de quien se ha identificado: el botón lo ve todo el mundo, pero
    /// sin identidad el [Authorize] manda al visitante al acceso (apartado 19).
    /// </summary>
    /// <param name="id">Identificador del funko.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Redirección a la cesta con el aviso en TempData.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Anadir(long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var funko = await servicio.GetByIdAsync(id, ct);
=======
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
>>>>>>> dev

        if (funko is null)
        {
            TempData["Error"] = "No se ha encontrado el Funko que quieres añadir.";
            return RedirectToAction(nameof(Index));
        }

        if (!cart.Anadir(funko))
        {
            TempData["Error"] = "No hay más unidades disponibles de este Funko.";
            return RedirectToAction(nameof(Index));
        }
        logger.LogInformation("Funko {Id} añadido al carrito", id);

        // El aviso "funko añadido" cruza el redirect en TempData y se borra al leerse.
        TempData["Success"] = "Funko añadido al carrito.";
        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Aumentar(long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var funko = await servicio.GetByIdAsync(id, ct);
        if (funko is null || !cart.Anadir(funko)) TempData["Error"] = "No hay stock suficiente para añadir otra unidad.";
=======
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
        if (funko is null || !cart.Anadir(funko))
            TempData["Error"] = "No hay stock suficiente para añadir otra unidad.";
>>>>>>> dev
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reducir(long id)
    {
        cart.Reducir(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Comprar(CancellationToken ct = default)
    {
        var lineas = cart.Lineas;
<<<<<<< HEAD
        if (lineas.Count == 0) { TempData["Error"] = "El carrito está vacío."; return RedirectToAction(nameof(Index)); }
=======
        if (lineas.Count == 0)
        {
            TempData["Error"] = "El carrito está vacío.";
            return RedirectToAction(nameof(Index));
        }
>>>>>>> dev
        if (!await servicio.ComprarAsync(lineas, ct))
        {
            TempData["Error"] = "No se pudo completar la compra: revisa el stock disponible.";
            return RedirectToAction(nameof(Index));
        }
        cart.Vaciar();
        TempData["Success"] = "Compra realizada correctamente. ¡Gracias!";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Quita la línea de un funko de la cesta.</summary>
    /// <param name="id">Identificador del funko.</param>
    /// <returns>Redirección a la cesta con el aviso en TempData.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Quitar(long id)
    {
        cart.Quitar(id);
        TempData["Success"] = "Funko quitado del carrito.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Vacía la cesta entera.</summary>
    /// <returns>Redirección a la cesta con el aviso en TempData.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Vaciar()
    {
        cart.Vaciar();
        TempData["Success"] = "Carrito vaciado.";
        return RedirectToAction(nameof(Index));
    }
}
