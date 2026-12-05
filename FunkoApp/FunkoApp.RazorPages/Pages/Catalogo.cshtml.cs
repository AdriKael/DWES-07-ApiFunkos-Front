using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages;

/// <summary>
/// Catálogo de la tienda: listado paginado con búsqueda por nombre y modo de vista.
/// La preferencia de vista (fichas o lista) se guarda en una cookie que escribe el
/// servidor con HttpOnly y Expires, como en el ejemplo de estado.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="logger">Logger de la página.</param>
public sealed class CatalogoModel(IFunkoService servicio, ILogger<CatalogoModel> logger) : PageModel
{
    private const int TamanoPagina = 12;

    /// <summary>Funkos que se pintan en la página actual.</summary>
    public List<FunkoDto> Funkos { get; private set; } = [];

    /// <summary>Total de funkos que cumplen el filtro.</summary>
    public int TotalResultados { get; private set; }

    /// <summary>Total de páginas del listado.</summary>
    public int TotalPaginas { get; private set; }

    /// <summary>Página actual.</summary>
    public int Pagina { get; private set; } = 1;

    /// <summary>Modo de vista pintado (fichas o lista), leído de la cookie de preferencias.</summary>
    public string Modo { get; private set; } = ViewPreference.PorDefecto;

    /// <summary>Nombre por el que buscar (viene de la query).</summary>
    [BindProperty(SupportsGet = true)]
    public string? Nombre { get; set; }

    /// <summary>
    /// Pinta el catálogo de la página pedida, o cambia la preferencia de vista si llega
    /// el parámetro modo.
    /// </summary>
    /// <param name="pagina">Página a mostrar.</param>
    /// <param name="modo">Nuevo modo de vista, si se pide cambiar la preferencia.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La página del catálogo, o la redirección al cambiar la preferencia.</returns>
    public async Task<IActionResult> OnGetAsync(int pagina = 1, string? modo = null, CancellationToken ct = default)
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

        Pagina = Math.Max(1, pagina);
        logger.LogDebug("Leyendo el catálogo, página {Pagina} en modo {Modo}", Pagina, Modo);

        var todos = await servicio.GetAllAsync(ct);

        // La baja lógica: el catálogo público solo muestra los funkos activos.
        var filtrados = todos.Where(f => f.Activo).ToList();

        if (!string.IsNullOrWhiteSpace(Nombre))
        {
            filtrados = filtrados
                .Where(f => f.Nombre.Contains(Nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        TotalResultados = filtrados.Count;
        TotalPaginas = Math.Max(1, (int)Math.Ceiling(TotalResultados / (double)TamanoPagina));
        Pagina = Math.Min(Pagina, TotalPaginas);
        Funkos = filtrados.Skip((Pagina - 1) * TamanoPagina).Take(TamanoPagina).ToList();
        return Page();
    }
}
