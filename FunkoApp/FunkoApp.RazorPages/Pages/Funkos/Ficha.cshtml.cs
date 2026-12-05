using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Funkos;

/// <summary>
/// La ficha de un funko. Es la página a la que se migra la acción Detalle del
/// FunkosController de la visión MVC (tarea 6) y responde igual: 200 con la ficha,
/// 404 si el funko no existe o está dado de baja.
/// La ruta que tenía la acción con atributo ([HttpGet("funkos/{id:int}")]) se
/// declara aquí con @page "~/funkos/{id:int}".
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="logger">Logger de la página.</param>
public sealed class FichaModel(IFunkoService servicio, ILogger<FichaModel> logger) : PageModel
{
    /// <summary>
    /// Funko cuya ficha se pinta. Se rellena en el handler: si no hay funko,
    /// se devuelve 404 antes de llegar a la vista.
    /// </summary>
    public FunkoDto Funko { get; private set; } = null!;

    /// <summary>Precio de referencia con IVA, ya formateado para la vista.</summary>
    public string PrecioConIva => (Funko.PrecioReferencia * 1.21m).ToString("C");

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
        var funko = await servicio.GetByIdAsync(id, ct);

        // El 404 lo decide el handler: sin esta comprobación, la vista recibiría un null.
        // Un funko dado de baja tampoco tiene ficha: ya no está en el catálogo.
        if (funko is null || !funko.Activo)
        {
            return NotFound();
        }

        logger.LogInformation("Ficha servida del funko {Id}", id);
        Funko = funko;
        return Page();
    }
}
