using FunkoApp.Shared.Data.Seed;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Infrastructures;
using FunkoApp.Shared.Models.Enums;
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoApp.RazorPages.Pages.Admin;

/// <summary>
/// Zona de gestión del catálogo: alta, edición y baja lógica de funkos.
/// El formulario enlaza el objeto completo <see cref="AltaViewModel"/> bajo el prefijo
/// <c>Alta.</c> (Alta.Nombre, Alta.Categoria...), con la subida de imagen sobre el
/// servicio de almacenamiento. Protegida con el rol Admin de Identity (tarea 11):
/// quien no lo tiene aterriza en la página de acceso denegado.
/// </summary>
/// <param name="servicio">Servicio del catálogo.</param>
/// <param name="almacenamiento">Servicio de almacenamiento de imágenes.</param>
/// <param name="cacheSalida">Almacén de la caché de salida, para vaciar su etiqueta al escribir.</param>
/// <param name="logger">Logger de la página.</param>
[Authorize(Roles = UserSeeder.RolAdmin)]
[RequestSizeLimit(10 * 1024 * 1024)]
public sealed class FunkosModel(
    IFunkoService servicio,
    IStorageService almacenamiento,
    IOutputCacheStore cacheSalida,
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
    public long DeleteId { get; set; }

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
            var funko = await servicio.GetByIdAsync(editar.Value, ct);

            if (funko is null)
            {
                TempData["Error"] = "No se ha encontrado el Funko que quieres editar.";
                return RedirectToPage();
            }

            // La precarga la hace el ViewModel compartido: las dos visiones la hacen igual.
            Alta = new AltaViewModel().ToFormViewModel(funko);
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

        var imagenAnterior = Alta.Id == 0 ? null : (await servicio.GetByIdAsync(Alta.Id, ct))?.Imagen;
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
            var creado = await servicio.CreateAsync(funko, ct);

            // La caché de salida enseña el catálogo: se vacía su etiqueta en cuanto se
            // escribe, para que el listado refleje el alta sin esperar a la caducidad (tarea 13).
            if (creado is not null)
            {
                await cacheSalida.EvictByTagAsync(OutputCacheConfig.Etiqueta, default);
            }

            TempData[creado is null ? "Error" : "Success"] = creado is null
                ? "Ya existe un Funko con ese nombre."
                : "Funko creado correctamente.";
            return RedirectToPage();
        }

        var existente = await servicio.GetByIdAsync(Alta.Id, ct);

        if (existente is null)
        {
            TempData["Error"] = "El Funko que intentas actualizar ya no existe.";
            return RedirectToPage();
        }

        var actualizado = await servicio.UpdateAsync(Alta.Id, funko, ct);
        if (actualizado is not null && !string.IsNullOrWhiteSpace(imagenAnterior) &&
            imagenAnterior != actualizado.Imagen)
            await EliminarSiNoEstaAsociadaAsync(imagenAnterior, ct);

        // La caché de salida se vacía solo si la edición ha tenido efecto (tarea 13).
        if (actualizado is not null)
        {
            await cacheSalida.EvictByTagAsync(OutputCacheConfig.Etiqueta, default);
        }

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
        var eliminado = await servicio.DeleteAsync(DeleteId, ct);

        // La caché de salida se vacía solo si la baja ha tenido efecto (tarea 13).
        if (eliminado)
        {
            await cacheSalida.EvictByTagAsync(OutputCacheConfig.Etiqueta, default);
        }

        TempData[eliminado ? "Success" : "Error"] = eliminado
            ? "Funko eliminado correctamente."
            : "No se ha encontrado el Funko que quieres eliminar.";
        return RedirectToPage();
    }

    /// <summary>Recupera un funko que estaba dado de baja.</summary>
    public async Task<IActionResult> OnPostRestoreAsync(CancellationToken ct = default)
    {
        var recuperado = await servicio.RestoreAsync(DeleteId, ct);

        // La caché de salida se vacía si el funko vuelve al catálogo (tarea 13).
        if (recuperado)
        {
            await cacheSalida.EvictByTagAsync(OutputCacheConfig.Etiqueta, default);
        }
        TempData[recuperado ? "Success" : "Error"] = recuperado
            ? "Funko recuperado correctamente."
            : "No se ha encontrado el Funko que quieres recuperar.";
        return RedirectToPage();
    }

    /// <summary>Desasocia la imagen de un funko y elimina el fichero si ya no lo usa nadie.</summary>
    public async Task<IActionResult> OnPostRemoveImageAsync(long imageFunkoId, CancellationToken ct = default)
    {
        var existente = await servicio.GetByIdAsync(imageFunkoId, ct);
        if (existente is null)
        {
            TempData["Error"] = "No se ha encontrado el Funko.";
            return RedirectToPage();
        }

        var imagenAnterior = existente.Imagen;
        var entidad = new FunkoApp.Shared.Models.Funko
        {
            Id = existente.Id, Nombre = existente.Nombre, Categoria = existente.Categoria,
            Anio = existente.Anio, PrecioReferencia = existente.PrecioReferencia,
            Imagen = null, Activo = existente.Activo, EsNovedad = existente.EsNovedad,
            Stock = existente.Stock, Etiquetas = existente.Etiquetas.ToList()
        };

        var actualizado = await servicio.UpdateAsync(imageFunkoId, entidad, ct);
        if (actualizado is null)
        {
            TempData["Error"] = "No se pudo quitar la imagen.";
            return RedirectToPage();
        }

        await EliminarSiNoEstaAsociadaAsync(imagenAnterior, ct);

        // La caché de salida se vacía: la ficha enseñaba la imagen que ya no está (tarea 13).
        await cacheSalida.EvictByTagAsync(OutputCacheConfig.Etiqueta, default);

        TempData["Success"] = "Imagen eliminada correctamente.";
        return RedirectToPage();
    }

    private async Task EliminarSiNoEstaAsociadaAsync(string? ruta, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(ruta)) return;
        var sigueAsociada = (await servicio.GetAllAsync(ct)).Any(f =>
            string.Equals(f.Imagen, ruta, StringComparison.OrdinalIgnoreCase));
        if (!sigueAsociada) almacenamiento.Delete(ruta);
    }

    /// <summary>
    /// Carga el listado completo del panel.
    /// </summary>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>Tarea asíncrona.</returns>
    private async Task LoadDataAsync(CancellationToken ct)
    {
        logger.LogDebug("Cargando el panel de administración de Funkos");

        Funkos = (await servicio.GetAllAsync(ct)).ToList();
    }
}
