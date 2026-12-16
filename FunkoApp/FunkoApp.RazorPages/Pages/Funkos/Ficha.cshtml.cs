using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Visitas;
<<<<<<< HEAD
=======
using FunkoApp.Shared.Services.Localization;
>>>>>>> dev
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Funkos;

/// <summary>
/// La ficha de un funko. Es la página a la que se migra la acción Detalle del
/// FunkosController de la visión MVC (tarea 6) y responde igual: 200 con la ficha,
/// 404 si el funko no existe o está dado de baja.
/// La ruta que tenía la acción con atributo ([HttpGet("funkos/{id:int}")]) se
/// declara aquí con @page "~/funkos/{id:int}".
/// Es también la plantilla donde ver cada funko: cada visita suma una vista en el
/// contador compartido (punto 17.5.1) y la página enseña el total.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="visitas">Contador de vistas compartido por todos los visitantes.</param>
/// <param name="logger">Logger de la página.</param>
public sealed class FichaModel(
<<<<<<< HEAD
    IFunkoService servicio,
=======
    ICatalogoService servicio,
>>>>>>> dev
    IContadorVistas visitas,
    ILogger<FichaModel> logger) : PageModel
{
    /// <summary>
    /// Funko cuya ficha se pinta. Se rellena en el handler: si no hay funko,
    /// se devuelve 404 antes de llegar a la vista.
    /// </summary>
    public FunkoDto Funko { get; private set; } = null!;

    /// <summary>Precio de referencia con IVA, ya formateado para la vista.</summary>
<<<<<<< HEAD
    public string PrecioConIva => Funko.PrecioFinal.ToString("C");

    /// <summary>Precio de referencia sin IVA.</summary>
    public string PrecioSinIva => Funko.PrecioReferencia.ToString("C");

    /// <summary>Vistas acumuladas del funko, contando esta.</summary>
    public int Vistas { get; private set; }
=======
    public string PrecioConIva => CurrencyConverter.Format(Funko.PrecioFinal);

    /// <summary>Precio de referencia sin IVA.</summary>
    public string PrecioSinIva => CurrencyConverter.Format(Funko.PrecioReferencia);

    /// <summary>Vistas acumuladas del funko, contando esta.</summary>
    public int Vistas
    {
        get; private set;
    }
>>>>>>> dev

    /// <summary>
    /// Handler que responde al GET de la página. El nombre OnGetAsync no se elige:
    /// es el que busca el framework por el verbo HTTP. Equivale al parámetro id
    /// que la acción recibía por la ruta.
    /// </summary>
    /// <param name="id">Identificador del funko, que llega por la ruta.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La página, o 404 si el funko no existe.</returns>
    public async Task<IActionResult> OnGetAsync(long id, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var funko = await servicio.GetByIdAsync(id, ct);
=======
        var funko = await servicio.GetFunkoByIdAsync(id, ct);
>>>>>>> dev

        // El 404 lo decide el handler: sin esta comprobación, la vista recibiría un null.
        // Un funko dado de baja tampoco tiene ficha: ya no está en el catálogo.
        if (funko is null || !funko.Activo)
        {
            return NotFound();
        }

        // Ver la ficha es una vista de verdad: se suma al contador de todos.
        Vistas = visitas.Incrementar(id);
        logger.LogInformation("Ficha servida del funko {Id} ({Vistas} vistas)", id, Vistas);
        Funko = funko;
        return Page();
    }
}
