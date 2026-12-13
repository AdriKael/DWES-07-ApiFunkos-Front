using Microsoft.AspNetCore.Http;

namespace FunkoApp.Shared.Services.Storage;

/// <summary>
/// Servicio de almacenamiento de imágenes subidas.
/// Toda la decisión de guardar un fichero vive aquí: el controlador y el PageModel
/// solo preguntan si se pudo guardar y qué ruta pública usar.
/// </summary>
public interface IStorageService
{
    /// <summary>
    /// Guarda una imagen subida si pasa las comprobaciones (extensión, tamaño y firma)
    /// con un nombre que decide el servidor.
    /// </summary>
    /// <param name="archivo">Imagen que llega del formulario.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Resultado con la ruta pública o con el motivo del rechazo.</returns>
    Task<StorageResult> SaveAsync(IFormFile archivo, CancellationToken cancellationToken = default);

    /// <summary>
    /// Convierte una ruta pública en la ruta física de disco, siempre dentro de wwwroot.
    /// </summary>
    /// <param name="rutaPublica">Ruta pública (por ejemplo, /uploads/funkos/foto.jpg).</param>
    /// <returns>La ruta física, o null si la ruta escapa de wwwroot o no existe.</returns>
    string? GetPhysicalPath(string? rutaPublica);

    /// <summary>Elimina del disco una imagen gestionada por el almacén.</summary>
    bool Delete(string? rutaPublica);
}
