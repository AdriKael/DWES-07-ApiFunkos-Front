using System.ComponentModel.DataAnnotations;
using ApiFunkosFront.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApiFunkosFront.Web.Pages.Admin;

[Authorize(Roles = "Administrador")]
public sealed class FunkosModel(FunkoApiService api, ILogger<FunkosModel> logger) : PageModel {
    public FunkoApiService Api { get; } = api;
    public List<FunkoDto> Funkos { get; private set; } = [];
    public List<CategoriaDto> Categorias { get; private set; } = [];
    public List<ProveedorDto> Proveedores { get; private set; } = [];
    public string? Error { get; private set; }

    [BindProperty] public FunkoForm Input { get; set; } = new();

    [BindProperty] public IFormFile? Archivo { get; set; }

    [BindProperty] public int DeleteId { get; set; }

    public async Task<IActionResult> OnGetAsync(int? editar, CancellationToken ct = default) {
        await LoadDataAsync(ct);

        if (editar.HasValue) {
            var funko = await api.GetFunkoByIdAsync(editar.Value, ct);
            if (funko is null) {
                TempData["Error"] = "No se ha encontrado el Funko que quieres editar.";
                return RedirectToPage();
            }

            Input = new FunkoForm {
                Id = funko.Id,
                Nombre = funko.Nombre,
                CategoriaId = funko.CategoriaId,
                ProveedorId = funko.ProveedorId,
                Stock = funko.Stock,
                Precio = funko.Precio
            };
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync(CancellationToken ct = default) {
        if (!ModelState.IsValid) {
            await LoadDataAsync(ct);
            return Page();
        }

        var token = User.FindFirst("access_token")?.Value;
        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        try {
            string? error;
            if (Input.Id == 0) {
                error = await api.CreateFunkoAsync(
                    Input.Nombre, Input.CategoriaId, Input.ProveedorId,
                    Input.Stock, Input.Precio, Archivo, token, ct);
            }
            else {
                var existente = await api.GetFunkoByIdAsync(Input.Id, ct);
                if (existente is null) {
                    TempData["Error"] = "El Funko que intentas actualizar ya no existe.";
                    return RedirectToPage();
                }

                error = await api.UpdateFunkoAsync(
                    Input.Id, Input.Nombre, Input.CategoriaId, Input.ProveedorId,
                    Input.Stock, Input.Precio, existente.Imagen, Archivo, token, ct);
            }

            if (error is not null) {
                TempData["Error"] = error;
                return RedirectToPage();
            }

            TempData["Success"] = Input.Id == 0
                ? "Funko creado correctamente."
                : "Funko actualizado correctamente.";
            return RedirectToPage();
        }
        catch (HttpRequestException ex) {
            logger.LogError(ex, "Error al guardar un Funko desde el panel de administración.");
            TempData["Error"] = "No se ha podido contactar con la API.";
            return RedirectToPage();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(CancellationToken ct = default) {
        var token = User.FindFirst("access_token")?.Value;
        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        var error = await api.DeleteFunkoAsync(DeleteId, token, ct);
        TempData[error is null ? "Success" : "Error"] =
            error ?? "Funko eliminado correctamente.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteImageAsync(
        int id,
        CancellationToken ct = default) {
        var token = User.FindFirst("access_token")?.Value;

        if (string.IsNullOrWhiteSpace(token))
            return Challenge();

        try {
            var error = await api.DeleteFunkoImageAsync(id, token, ct);

            if (error is not null)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Imagen eliminada correctamente.";
        }
        catch (HttpRequestException ex) {
            logger.LogError(ex, "Error al eliminar la imagen del Funko {FunkoId}.", id);
            TempData["Error"] = "No se ha podido contactar con la API para eliminar la imagen.";
        }

        return RedirectToPage(new { editar = id });
    }

    private async Task LoadDataAsync(CancellationToken ct) {
        try {
            Funkos = await api.GetAllFunkosAsync(null, ct);
            Categorias = await api.GetCategoriasAsync(ct);
            Proveedores = await api.GetProveedoresAsync(ct);
        }
        catch (HttpRequestException ex) {
            logger.LogError(ex, "No se pudo cargar el panel de administración de Funkos.");
            Error = "No se han podido cargar los datos. Comprueba que la API esté disponible.";
        }
    }

    public sealed class FunkoForm {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "Selecciona una categoría.")]
        public string CategoriaId { get; set; } = "";

        [Required(ErrorMessage = "Selecciona un proveedor.")]
        public string ProveedorId { get; set; } = "";

        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
        public int Stock { get; set; }

        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal Precio { get; set; }
    }
}