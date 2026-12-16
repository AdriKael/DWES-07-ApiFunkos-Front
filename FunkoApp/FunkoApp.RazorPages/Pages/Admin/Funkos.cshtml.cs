using FunkoApp.Shared.Data.Seed;
using FunkoApp.Shared.Dtos;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Admin;

/// <summary>
/// Zona de gestión del catálogo: alta, edición y baja lógica de funkos.
/// El formulario enlaza el objeto completo <see cref="AltaViewModel"/> bajo el prefijo
<<<<<<< HEAD
/// <c>Alta.</c> (Alta.Nombre, Alta.Categoria...), con la subida de imagen sobre el
=======
/// <c>Alta.</c> (Alta.Nombre, Alta.CategoriaCatalogoId, Alta.ProveedorId...), con la subida de imagen sobre el
>>>>>>> dev
/// servicio de almacenamiento. Protegida con el rol Admin de Identity (tarea 11):
/// quien no lo tiene aterriza en la página de acceso denegado.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="almacenamiento">Servicio de almacenamiento de imágenes.</param>
/// <param name="logger">Logger de la página.</param>
[Authorize(Roles = UserSeeder.RolAdmin)]
[RequestSizeLimit(10 * 1024 * 1024)]
public sealed class FunkosModel(
<<<<<<< HEAD
    IFunkoService servicio,
=======
    ICatalogoService servicio,
>>>>>>> dev
    IStorageService almacenamiento,
    ILogger<FunkosModel> logger) : PageModel
{
    /// <summary>Funkos del catálogo (también los dados de baja).</summary>
    public List<FunkoDto> Funkos { get; private set; } = [];

    /// <summary>
    /// Formulario de alta y edición. Su nombre es el prefijo con el que el Model Binding
    /// enlaza el objeto completo desde la vista.
    /// </summary>
    [BindProperty]
    public AltaViewModel Alta { get; set; } = new();

    /// <summary>Identificador del funko a dar de baja.</summary>
    [BindProperty]
<<<<<<< HEAD
    public long DeleteId { get; set; }
=======
    public long DeleteId
    {
        get; set;
    }
>>>>>>> dev

    /// <summary>
    /// Pinta el panel y, si llega <c>editar</c>, precarga el formulario con ese funko.
    /// </summary>
    /// <param name="editar">Identificador del funko a editar, si se pide.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>La página, o redirección al propio panel si el funko ya no existe.</returns>
    public async Task<IActionResult> OnGetAsync(long? editar, CancellationToken ct = default)
    {
        await LoadDataAsync(ct);

        if (editar.HasValue)
        {
<<<<<<< HEAD
            var funko = await servicio.GetByIdAsync(editar.Value, ct);
=======
            var funko = await servicio.GetFunkoByIdAsync(editar.Value, ct);
>>>>>>> dev

            if (funko is null)
            {
                TempData["Error"] = "No se ha encontrado el Funko que quieres editar.";
                return RedirectToPage();
            }

            // La precarga la hace el ViewModel compartido: las dos visiones la hacen igual.
            Alta = new AltaViewModel().ToFormViewModel(funko);
<<<<<<< HEAD
=======
            Alta.Categorias = await servicio.GetAllCategoriasAsync(ct);
            Alta.Proveedores = await servicio.GetAllProveedoresAsync(ct);
>>>>>>> dev
        }

        return Page();
    }

    /// <summary>
    /// Recibe el formulario de alta o edición y lo guarda con el servicio del catálogo.
    /// El patrón es Post-Redirect-Get: el POST no pinta nada, redirige y el aviso viaja en TempData.
    /// </summary>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Redirección al propio panel con el aviso correspondiente.</returns>
    public async Task<IActionResult> OnPostSaveAsync(CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            await LoadDataAsync(ct);
            return Page();
        }

<<<<<<< HEAD
        var imagenAnterior = Alta.Id == 0 ? null : (await servicio.GetByIdAsync(Alta.Id, ct))?.Imagen;
=======
        var imagenAnterior = Alta.Id == 0 ? null : (await servicio.GetFunkoByIdAsync(Alta.Id, ct))?.Imagen;
>>>>>>> dev
        var funko = Alta.ToEntity();

        // La imagen la guarda el servicio de almacenamiento: valida tipo, tamaño y firma
        // y decide el nombre. Si rechaza el fichero, el formulario vuelve con el motivo.
        if (Alta.ImagenFile is not null)
        {
            var resultado = await almacenamiento.SaveAsync(Alta.ImagenFile, ct);

            if (!resultado.Ok)
            {
                ModelState.AddModelError(nameof(Alta.ImagenFile), resultado.Mensaje!);
                await LoadDataAsync(ct);
                return Page();
            }

            funko.Imagen = resultado.Ruta;
        }

        if (Alta.Id == 0)
        {
<<<<<<< HEAD
            var creado = await servicio.CreateAsync(funko, ct);
=======
            var creado = await servicio.CreateFunkoAsync(funko, ct);
>>>>>>> dev
            TempData[creado is null ? "Error" : "Success"] = creado is null
                ? "Ya existe un Funko con ese nombre."
                : "Funko creado correctamente.";
            return RedirectToPage();
        }

<<<<<<< HEAD
        var existente = await servicio.GetByIdAsync(Alta.Id, ct);
=======
        var existente = await servicio.GetFunkoByIdAsync(Alta.Id, ct);
>>>>>>> dev

        if (existente is null)
        {
            TempData["Error"] = "El Funko que intentas actualizar ya no existe.";
            return RedirectToPage();
        }

<<<<<<< HEAD
        var actualizado = await servicio.UpdateAsync(Alta.Id, funko, ct);
=======
        var actualizado = await servicio.UpdateFunkoAsync(Alta.Id, funko, ct);
>>>>>>> dev
        if (actualizado is not null && !string.IsNullOrWhiteSpace(imagenAnterior) &&
            imagenAnterior != actualizado.Imagen)
            await EliminarSiNoEstaAsociadaAsync(imagenAnterior, ct);

        TempData[actualizado is null ? "Error" : "Success"] = actualizado is null
            ? "Ya existe otro Funko con ese nombre."
            : "Funko actualizado correctamente.";
        return RedirectToPage();
    }

    /// <summary>
    /// Da de baja un funko del catálogo (baja lógica, sobre un POST con su token).
    /// </summary>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Redirección al propio panel con el aviso correspondiente.</returns>
    public async Task<IActionResult> OnPostDeleteAsync(CancellationToken ct = default)
    {
<<<<<<< HEAD
        var eliminado = await servicio.DeleteAsync(DeleteId, ct);
=======
        var eliminado = await servicio.DeleteFunkoAsync(DeleteId, ct);
>>>>>>> dev
        TempData[eliminado ? "Success" : "Error"] = eliminado
            ? "Funko eliminado correctamente."
            : "No se ha encontrado el Funko que quieres eliminar.";
        return RedirectToPage();
    }

    /// <summary>Recupera un funko que estaba dado de baja.</summary>
    public async Task<IActionResult> OnPostRestoreAsync(CancellationToken ct = default)
    {
<<<<<<< HEAD
        var recuperado = await servicio.RestoreAsync(DeleteId, ct);
=======
        var recuperado = await servicio.RestoreFunkoAsync(DeleteId, ct);
>>>>>>> dev
        TempData[recuperado ? "Success" : "Error"] = recuperado
            ? "Funko recuperado correctamente."
            : "No se ha encontrado el Funko que quieres recuperar.";
        return RedirectToPage();
    }

    /// <summary>Desasocia la imagen de un funko y elimina el fichero si ya no lo usa nadie.</summary>
    public async Task<IActionResult> OnPostRemoveImageAsync(long imageFunkoId, CancellationToken ct = default)
    {
<<<<<<< HEAD
        var existente = await servicio.GetByIdAsync(imageFunkoId, ct);
=======
        var existente = await servicio.GetFunkoByIdAsync(imageFunkoId, ct);
>>>>>>> dev
        if (existente is null)
        {
            TempData["Error"] = "No se ha encontrado el Funko.";
            return RedirectToPage();
        }

        var imagenAnterior = existente.Imagen;
        var entidad = new FunkoApp.Shared.Models.Funko
        {
<<<<<<< HEAD
            Id = existente.Id, Nombre = existente.Nombre, Categoria = existente.Categoria,
            Anio = existente.Anio, PrecioReferencia = existente.PrecioReferencia,
            Imagen = null, Activo = existente.Activo, EsNovedad = existente.EsNovedad,
            Stock = existente.Stock, Etiquetas = existente.Etiquetas.ToList()
        };

        var actualizado = await servicio.UpdateAsync(imageFunkoId, entidad, ct);
=======
            Id = existente.Id,
            Nombre = existente.Nombre,
            CategoriaCatalogoId = existente.CategoriaId,
            ProveedorId = existente.ProveedorId,
            Anio = existente.Anio,
            PrecioReferencia = existente.PrecioReferencia,
            Imagen = null,
            Activo = existente.Activo,
            EsNovedad = existente.EsNovedad,
            Stock = existente.Stock,
            Etiquetas = existente.Etiquetas.ToList()
        };

        var actualizado = await servicio.UpdateFunkoAsync(imageFunkoId, entidad, ct);
>>>>>>> dev
        if (actualizado is null)
        {
            TempData["Error"] = "No se pudo quitar la imagen.";
            return RedirectToPage();
        }

        await EliminarSiNoEstaAsociadaAsync(imagenAnterior, ct);
        TempData["Success"] = "Imagen eliminada correctamente.";
        return RedirectToPage();
    }

    private async Task EliminarSiNoEstaAsociadaAsync(string? ruta, CancellationToken ct)
    {
<<<<<<< HEAD
        if (string.IsNullOrWhiteSpace(ruta)) return;
        var sigueAsociada = (await servicio.GetAllAsync(ct)).Any(f =>
            string.Equals(f.Imagen, ruta, StringComparison.OrdinalIgnoreCase));
        if (!sigueAsociada) almacenamiento.Delete(ruta);
=======
        if (string.IsNullOrWhiteSpace(ruta))
            return;
        var sigueAsociada = (await servicio.GetAllFunkosAsync(ct)).Any(f =>
            string.Equals(f.Imagen, ruta, StringComparison.OrdinalIgnoreCase));
        if (!sigueAsociada)
            almacenamiento.Delete(ruta);
>>>>>>> dev
    }

    /// <summary>
    /// Carga el listado completo del panel.
    /// </summary>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Tarea asíncrona.</returns>
    private async Task LoadDataAsync(CancellationToken ct)
    {
        logger.LogDebug("Cargando el panel de administración de Funkos");

<<<<<<< HEAD
        Funkos = (await servicio.GetAllAsync(ct)).ToList();
=======
        Funkos = (await servicio.GetAllFunkosAsync(ct)).ToList();
        Alta.Categorias = await servicio.GetAllCategoriasAsync(ct);
        Alta.Proveedores = await servicio.GetAllProveedoresAsync(ct);
>>>>>>> dev
    }
}
