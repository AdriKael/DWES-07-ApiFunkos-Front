using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models.Enums;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages;

/// <summary>
/// Catálogo por categorías: el desplegable recorre los valores del enum de categorías
/// y el listado muestra los funkos de la seleccionada, como en los ejemplos de clase,
/// donde el enum se enlaza desde la query string.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="logger">Logger de la página.</param>
public sealed class CategoriasModel(IFunkoService servicio, ILogger<CategoriasModel> logger) : PageModel
{
    private const int TamanoPagina = 12;

    /// <summary>Categorías del catálogo (los valores del enum).</summary>
    public List<Categoria> Categorias { get; private set; } = [];

    /// <summary>Funkos que se pintan en la página actual.</summary>
    public List<FunkoDto> Funkos { get; private set; } = [];

    /// <summary>Total de funkos que cumplen el filtro.</summary>
    public int TotalResultados { get; private set; }

    /// <summary>Total de páginas del listado.</summary>
    public int TotalPaginas { get; private set; }

    /// <summary>Página actual.</summary>
    public int Pagina { get; private set; } = 1;

    /// <summary>Categoría seleccionada (se enlaza desde la query string con su nombre).</summary>
    [BindProperty(SupportsGet = true)]
    public Categoria? Categoria { get; set; }

    /// <summary>Nombre por el que buscar dentro de la categoría (viene de la query).</summary>
    [BindProperty(SupportsGet = true)]
    public string? Nombre { get; set; }

    /// <summary>
    /// Pinta el catálogo de la categoría pedida.
    /// </summary>
    /// <param name="pagina">Página a mostrar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Tarea asíncrona.</returns>
    public async Task OnGetAsync(int pagina = 1, CancellationToken ct = default)
    {
        Pagina = Math.Max(1, pagina);
        logger.LogDebug("Leyendo el catálogo de la categoría {Categoria}, página {Pagina}", Categoria, Pagina);

        Categorias = Enum.GetValues<Categoria>().ToList();

        if (Categoria is null)
        {
            return;
        }

        var todos = await servicio.GetAllAsync(ct);

        // La baja lógica: el catálogo público solo muestra los funkos activos.
        var filtrados = todos
            .Where(f => f.Activo && f.Categoria == Categoria)
            .ToList();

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
    }
}
