using FunkoApp.Shared.Services.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Funkos;

/// <summary>
/// Descarga de una imagen del catálogo con Content-Disposition: attachment.
/// Esta página no pinta vista: su handler devuelve el fichero. La ruta pública se
/// resuelve contra wwwroot con la defensa contra rutas trucadas: si escapa del
/// directorio de subidas, la respuesta es 404 y no se sirve nada.
/// </summary>
/// <param name="almacenamiento">Servicio de almacenamiento de imágenes.</param>
public sealed class DescargarModel(IStorageService almacenamiento) : PageModel
{
    /// <summary>
    /// Handler que responde al GET de la descarga. Equivale a la acción Descargar
    /// de la visión MVC: mismas URL, mismas respuestas.
    /// </summary>
    /// <param name="ruta">Ruta pública de la imagen (por ejemplo, /uploads/funkos/foto.jpg).</param>
    /// <returns>El fichero como descarga, o 404 si la ruta no es válida.</returns>
    public IActionResult OnGet(string? ruta)
    {
        var fisica = almacenamiento.GetPhysicalPath(ruta);

        if (fisica is null)
        {
            return NotFound();
        }

        return new PhysicalFileResult(fisica, "application/octet-stream")
        {
            FileDownloadName = Path.GetFileName(ruta)
        };
    }
}
