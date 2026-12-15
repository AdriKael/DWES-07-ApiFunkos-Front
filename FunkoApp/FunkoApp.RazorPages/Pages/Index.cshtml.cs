using FunkoApp.Shared.Config;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace FunkoApp.RazorPages.Pages;

/// <summary>
/// Portada de la tienda. El PageModel solo hace una cosa: pedirle los datos al servicio
/// y dejarlos en una propiedad que la vista pueda leer. Ni consulta la base de datos
/// ni monta HTML.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="tienda">Configuración de la tienda (sección Tienda de la configuración).</param>
/// <param name="logger">Logger de la página.</param>
public sealed class IndexModel(
    IFunkoService servicio,
    IOptions<TiendaConfig> tienda,
    ILogger<IndexModel> logger) : PageModel
{
    /// <summary>
    /// Funkos destacados de la portada: las novedades del catálogo activo.
    /// La vista itera esta propiedad; nunca ve la entidad Funko.
    /// </summary>
    public IReadOnlyList<FunkoDto> Destacados { get; private set; } = [];

    /// <summary>Nombre de la tienda; cambia con la configuración del entorno activo.</summary>
    public string Nombre { get; private set; } = "";

    /// <summary>Moneda en la que se enseñan los importes.</summary>
    public string Moneda { get; private set; } = "";

    /// <summary>Tipo de IVA de la tienda (21 es el 21 %).</summary>
    public decimal Iva { get; private set; }

    /// <summary>
    /// Handler que responde al GET de la página. El nombre OnGetAsync no se elige:
    /// es el que busca el framework por el verbo HTTP.
    /// </summary>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Tarea asíncrona.</returns>
    public async Task OnGetAsync(CancellationToken ct = default)
    {
        // La configuración de la tienda llega como objeto: una sección del JSON, una
        // clase, un objeto (tarea 12). Cada entorno trae la suya sin tocar código.
        Nombre = tienda.Value.Nombre;
        Moneda = tienda.Value.Moneda;
        Iva = tienda.Value.Iva;

        var todos = await servicio.GetAllAsync(ct);

        // La portada enseña las novedades del catálogo activo (tarea 2 de la práctica).
        Destacados = todos.Where(f => f.Activo && f.EsNovedad).ToList();

        // Contador de visitas en sesión: la primera visita lo crea y desde ese momento
        // la cookie de sesión aparece en F12 (pestaña Application > Cookies).
        var visitas = HttpContext.Session.GetInt32("visitas") ?? 0;
        ViewData["Visitas"] = visitas + 1;
        HttpContext.Session.SetInt32("visitas", visitas + 1);

        logger.LogInformation("Portada servida con {Total} destacados", Destacados.Count);
    }
}
