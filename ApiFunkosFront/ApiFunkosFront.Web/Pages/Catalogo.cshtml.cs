using ApiFunkosFront.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApiFunkosFront.Web.Pages;

public sealed class CatalogoModel(FunkoApiService api, ILogger<CatalogoModel> logger) : PageModel {
    private const int TamanoPagina = 12;
    public FunkoApiService Api { get; } = api;
    public List<FunkoDto> Funkos { get; private set; } = [];
    public int TotalResultados { get; private set; }
    public int TotalPaginas { get; private set; }
    public int Pagina { get; private set; } = 1;

    [BindProperty(SupportsGet = true)] public string? Nombre { get; set; }
    public string? Error { get; private set; }

    public async Task OnGetAsync(int pagina = 1, CancellationToken ct = default) {
        Pagina = Math.Max(1, pagina);
        try {
            var todos = await api.GetAllFunkosAsync(Nombre, ct);

            TotalResultados = todos.Count;
            TotalPaginas = Math.Max(1, (int)Math.Ceiling(TotalResultados / (double)TamanoPagina));
            Pagina = Math.Min(Pagina, TotalPaginas);
            Funkos = todos.Skip((Pagina - 1) * TamanoPagina).Take(TamanoPagina).ToList();
        }
        catch (HttpRequestException ex) {
            logger.LogError(ex, "No se pudo consultar el catálogo de Funkos.");
            Error = "No se ha podido conectar con la API. Comprueba que esté iniciada y vuelve a intentarlo.";
        }
        catch (TaskCanceledException) {
            Error = "La API ha tardado demasiado en responder. Inténtalo de nuevo.";
        }
    }
}