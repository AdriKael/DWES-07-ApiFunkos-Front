using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages;

/// <summary>
/// Catálogo completo de la tienda con búsqueda por nombre y modo de vista.
/// La preferencia de vista (fichas o lista) se guarda en una cookie que escribe el
/// servidor con HttpOnly y Expires, como en el ejemplo de estado.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="logger">Logger de la página.</param>
<<<<<<< HEAD
public sealed class CatalogoModel(IFunkoService servicio, ILogger<CatalogoModel> logger) : PageModel
=======
public sealed class CatalogoModel(ICatalogoService servicio, ILogger<CatalogoModel> logger) : PageModel
>>>>>>> dev
{
    /// <summary>Funkos que se pintan en la página actual.</summary>
    public List<FunkoDto> Funkos { get; private set; } = [];

    /// <summary>Total de funkos que cumplen el filtro.</summary>
<<<<<<< HEAD
    public int TotalResultados { get; private set; }
=======
    public int TotalResultados
    {
        get; private set;
    }
>>>>>>> dev

    /// <summary>Modo de vista pintado (fichas o lista), leído de la cookie de preferencias.</summary>
    public string Modo { get; private set; } = ViewPreference.PorDefecto;

    /// <summary>Nombre por el que buscar (viene de la query).</summary>
    [BindProperty(SupportsGet = true)]
<<<<<<< HEAD
    public string? Nombre { get; set; }
=======
    public string? Nombre
    {
        get; set;
    }
>>>>>>> dev

    /// <summary>
    /// Pinta el catálogo completo, o cambia la preferencia de vista si llega
    /// el parámetro modo.
    /// </summary>
    /// <param name="modo">Nuevo modo de vista, si se pide cambiar la preferencia.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La página del catálogo, o la redirección al cambiar la preferencia.</returns>
    public async Task<IActionResult> OnGetAsync(string? modo = null, CancellationToken ct = default)
    {
        // Cambiar la preferencia es un GET que solo escribe una cookie y redirige de
        // vuelta al catálogo: no toca datos, así que no necesita POST ni token.
        if (modo is not null)
        {
            Response.Cookies.Append(ViewPreference.CookieName, ViewPreference.Normaliza(modo), new CookieOptions
            {
                HttpOnly = true,                             // el script de la página no la lee
                Expires = DateTimeOffset.UtcNow.AddDays(30), // persistente, no de sesión
                SameSite = SameSiteMode.Lax,                 // no viaja en peticiones cruzadas
                Path = "/"                                   // vale para toda la aplicación
            });
            return RedirectToPage();
        }

        // Un valor que el servidor no escribió (una cookie manipulada) cae en el modo
        // por defecto en vez de llegar a la vista.
        Modo = ViewPreference.Normaliza(Request.Cookies[ViewPreference.CookieName]);

        logger.LogDebug("Leyendo el catálogo completo en modo {Modo}", Modo);

<<<<<<< HEAD
        var todos = await servicio.GetAllAsync(ct);
=======
        var todos = await servicio.GetAllFunkosAsync(ct);
>>>>>>> dev

        // La baja lógica: el catálogo público solo muestra los funkos activos.
        var filtrados = todos.Where(f => f.Activo).ToList();

        if (!string.IsNullOrWhiteSpace(Nombre))
        {
            filtrados = filtrados
                .Where(f => f.Nombre.Contains(Nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        TotalResultados = filtrados.Count;
        Funkos = filtrados;
        return Page();
    }
}
