using FunkoApp.Shared.Dtos;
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
    }
}
