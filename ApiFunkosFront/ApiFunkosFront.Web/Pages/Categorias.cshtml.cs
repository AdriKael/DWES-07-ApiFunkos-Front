using ApiFunkosFront.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApiFunkosFront.Web.Pages;

public sealed class CategoriasModel(FunkoApiService api, ILogger<CategoriasModel> logger) : PageModel
{
    private const int TamanoPagina = 12;
    public FunkoApiService Api { get; } = api;
    public List<FunkoDto> Funkos { get; private set; } = [];
    public List<CategoriaDto> Categorias { get; private set; } = [];
    public CategoriaDto? CategoriaSeleccionada { get; private set; }
    public int TotalResultados { get; private set; }
    public int TotalPaginas { get; private set; }
    public int Pagina { get; private set; } = 1;

    [BindProperty(SupportsGet = true)] public string? Nombre { get; set; }
    [BindProperty(SupportsGet = true)] public string? CategoriaId { get; set; }
    public string? Error { get; private set; }

    public async Task OnGetAsync(int pagina = 1, CancellationToken ct = default)
    {
        Pagina = Math.Max(1, pagina);
        try
        {
            Categorias = await api.GetCategoriasAsync(ct);
            if (string.IsNullOrWhiteSpace(CategoriaId)) return;

            CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == CategoriaId);
            if (CategoriaSeleccionada is null) return;

            var todos = await api.GetAllFunkosAsync(Nombre, ct);
            todos = todos.Where(f => f.CategoriaId == CategoriaId).ToList();
            TotalResultados = todos.Count;
            TotalPaginas = Math.Max(1, (int)Math.Ceiling(TotalResultados / (double)TamanoPagina));
            Pagina = Math.Min(Pagina, TotalPaginas);
            Funkos = todos.Skip((Pagina - 1) * TamanoPagina).Take(TamanoPagina).ToList();
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "No se pudo consultar el catálogo de la categoría.");
            Error = "No se ha podido conectar con la API. Comprueba que esté iniciada y vuelve a intentarlo.";
        }
        catch (TaskCanceledException)
        {
            Error = "La API ha tardado demasiado en responder. Inténtalo de nuevo.";
        }
    }
}
