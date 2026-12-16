using FunkoApp.Shared.Dtos;
<<<<<<< HEAD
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
    /// <summary>Categorías del catálogo (los valores del enum).</summary>
    public List<Categoria> Categorias { get; private set; } = [];

    /// <summary>Funkos que se pintan en la página actual.</summary>
    public List<FunkoDto> Funkos { get; private set; } = [];

    /// <summary>Total de funkos que cumplen el filtro.</summary>
    public int TotalResultados { get; private set; }

    /// <summary>Categoría seleccionada (se enlaza desde la query string con su nombre).</summary>
    [BindProperty(SupportsGet = true)]
    public Categoria? Categoria { get; set; }

    /// <summary>Nombre por el que buscar dentro de la categoría (viene de la query).</summary>
    [BindProperty(SupportsGet = true)]
    public string? Nombre { get; set; }

    /// <summary>
    /// Pinta el catálogo de la categoría pedida.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Tarea asíncrona.</returns>
    public async Task OnGetAsync(CancellationToken ct = default)
    {
        logger.LogDebug("Leyendo el catálogo completo de la categoría {Categoria}", Categoria);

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
        Funkos = filtrados;
=======
using FunkoApp.Shared.Dtos.Categorias;
using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace FunkoApp.RazorPages.Pages;

public sealed class CategoriasModel(ICatalogoService servicio, ILogger<CategoriasModel> logger) : PageModel
{
    public List<CategoriaDto> Categorias { get; private set; } = [];
    public List<FunkoDto> Funkos { get; private set; } = [];
    public int TotalResultados
    {
        get; private set;
    }
    [BindProperty(SupportsGet = true)]
    public int? CategoriaId
    {
        get; set;
    }
    [BindProperty(SupportsGet = true)]
    public string? Nombre
    {
        get; set;
    }
    public string? CategoriaNombre => Categorias.FirstOrDefault(x => x.Id == CategoriaId)?.Nombre;
    public async Task OnGetAsync(CancellationToken ct = default)
    {
        Categorias = (await servicio.GetAllCategoriasAsync(ct)).ToList();
        if (CategoriaId is null)
            return;
        var filtrados = (await servicio.GetAllFunkosAsync(ct)).Where(f => f.Activo && f.CategoriaId == CategoriaId).ToList();
        if (!string.IsNullOrWhiteSpace(Nombre))
            filtrados = filtrados.Where(f => f.Nombre.Contains(Nombre.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        Funkos = filtrados;
        TotalResultados = filtrados.Count;
        logger.LogDebug("Listado de categoría {CategoriaId}: {Total}", CategoriaId, TotalResultados);
>>>>>>> dev
    }
}
