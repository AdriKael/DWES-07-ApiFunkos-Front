using Microsoft.AspNetCore.Http;

namespace FunkoApp.Shared.Services.Storage;

/// <summary>
///     Implementación del servicio de almacenamiento sobre wwwroot/uploads/funkos.
///     Las comprobaciones, en orden: extensión (lista blanca), tamaño por fichero y firma
///     de los primeros bytes. El nombre lo decide el servidor, nunca el cliente: combina
///     fecha, un fragmento de GUID y el nombre saneado, de modo que dos subidas con el
///     mismo nombre no se pisan y un nombre con "../" no escribe fuera del almacén.
/// </summary>
/// <param name="env">Entorno de la aplicación, para localizar wwwroot.</param>
/// <param name="configuration">Configuración (sección Storage).</param>
/// <param name="logger">Logger del servicio.</param>
public class StorageService(IWebHostEnvironment env, IConfiguration configuration, ILogger<StorageService> logger)
<<<<<<< HEAD
    : IStorageService {
=======
    : IStorageService
{
>>>>>>> dev
    /// <summary>Carpeta del almacén dentro de wwwroot.</summary>
    private const string _carpeta = "uploads/funkos";

    /// <summary>Extensión y tamaño por defecto si la configuración no los fija.</summary>
    private static readonly string[] _extensionesPorDefecto = [".jpg", ".jpeg", ".png", ".gif"];

    /// <inheritdoc />
<<<<<<< HEAD
    public async Task<StorageResult> SaveAsync(IFormFile archivo, CancellationToken cancellationToken = default) {
=======
    public async Task<StorageResult> SaveAsync(IFormFile archivo, CancellationToken cancellationToken = default)
    {
>>>>>>> dev
        // 1) Extensión: lista blanca configurable en appsettings (Storage:AllowedExtensions).
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var permitidas = configuration.GetSection("Storage:AllowedExtensions").Get<string[]>() ??
                         _extensionesPorDefecto;

<<<<<<< HEAD
        if (!permitidas.Contains(extension)) {
=======
        if (!permitidas.Contains(extension))
        {
>>>>>>> dev
            logger.LogWarning("Rechazada la subida {Archivo}: la extensión {Extension} no está permitida",
                archivo.FileName, extension);
            return StorageResult.Fallo($"La extensión {extension} no está permitida.");
        }

        // 2) Tamaño por fichero (Storage:MaxFileSize, 5 MB por defecto).
        var maximo = configuration.GetValue("Storage:MaxFileSize", 5L * 1024 * 1024);

<<<<<<< HEAD
        if (archivo.Length > maximo) {
=======
        if (archivo.Length > maximo)
        {
>>>>>>> dev
            logger.LogWarning("Rechazada la subida {Archivo}: pesa {Tamano} bytes", archivo.FileName, archivo.Length);
            return StorageResult.Fallo("La imagen supera el tamaño máximo permitido (5 MB).");
        }

        // 3) Firma: los primeros bytes se comparan con la firma real del formato.
        //    Renombrar un .exe a .jpg no basta.
<<<<<<< HEAD
        if (!await FirmaValidaAsync(archivo, extension, cancellationToken)) {
=======
        if (!await FirmaValidaAsync(archivo, extension, cancellationToken))
        {
>>>>>>> dev
            logger.LogWarning("Rechazada la subida {Archivo}: su firma no corresponde a la extensión {Extension}",
                archivo.FileName, extension);
            return StorageResult.Fallo("El contenido del fichero no corresponde con su extensión.");
        }

        // 4) Nombre que decide el servidor: fecha + fragmento de GUID + nombre saneado.
        var nombre =
            $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N")[..8]}_{Sanea(Path.GetFileNameWithoutExtension(archivo.FileName))}{extension}";
        var carpetaFisica = Path.Combine(RootWeb(), "uploads", "funkos");
        Directory.CreateDirectory(carpetaFisica);

        var destino = Path.Combine(carpetaFisica, nombre);
<<<<<<< HEAD
        await using (var stream = File.Create(destino)) {
=======
        await using (var stream = File.Create(destino))
        {
>>>>>>> dev
            await archivo.CopyToAsync(stream, cancellationToken);
        }

        logger.LogInformation("Imagen guardada como {Ruta}", $"/{_carpeta}/{nombre}");
        return StorageResult.Exito($"/{_carpeta}/{nombre}");
    }

    /// <inheritdoc />
<<<<<<< HEAD
    public string? GetPhysicalPath(string? rutaPublica) {
        if (string.IsNullOrWhiteSpace(rutaPublica)) return null;
=======
    public string? GetPhysicalPath(string? rutaPublica)
    {
        if (string.IsNullOrWhiteSpace(rutaPublica))
            return null;
>>>>>>> dev

        var root = RootWeb();
        var relativa = rutaPublica.Replace('/', Path.DirectorySeparatorChar)
            .TrimStart(Path.DirectorySeparatorChar);
        var fisica = Path.GetFullPath(Path.Combine(root, relativa));

        // Defensa contra rutas trucadas: si la ruta escapa de wwwroot (con "../" o con una
        // ruta absoluta), no hay descarga que valga.
<<<<<<< HEAD
        if (!fisica.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) {
=======
        if (!fisica.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
>>>>>>> dev
            logger.LogWarning("Ruta de descarga fuera de wwwroot: {Ruta}", rutaPublica);
            return null;
        }

        return File.Exists(fisica) ? fisica : null;
    }

    /// <inheritdoc />
<<<<<<< HEAD
    public bool Delete(string? rutaPublica) {
        if (string.IsNullOrWhiteSpace(rutaPublica)) return false;

        try {
=======
    public bool Delete(string? rutaPublica)
    {
        if (string.IsNullOrWhiteSpace(rutaPublica))
            return false;

        try
        {
>>>>>>> dev
            // Solo se permite borrar ficheros del almacén de imágenes, nunca otros
            // recursos de wwwroot aunque la ruta pública sea válida.
            var rutaNormalizada = rutaPublica.Replace('\\', '/');
            const string Prefijo = "/uploads/funkos/";
<<<<<<< HEAD
            if (!rutaNormalizada.StartsWith(Prefijo, StringComparison.OrdinalIgnoreCase)) {
=======
            if (!rutaNormalizada.StartsWith(Prefijo, StringComparison.OrdinalIgnoreCase))
            {
>>>>>>> dev
                logger.LogWarning("Se ha rechazado el borrado de una ruta ajena al almacén: {Ruta}", rutaPublica);
                return false;
            }

            var nombre = rutaNormalizada[Prefijo.Length..];
            // El almacén guarda cada imagen directamente en la carpeta, sin subdirectorios.
            if (string.IsNullOrWhiteSpace(nombre) || nombre is "." or ".." ||
<<<<<<< HEAD
                nombre.Contains('/') || nombre.Contains('\\') || Path.GetFileName(nombre) != nombre) {
=======
                nombre.Contains('/') || nombre.Contains('\\') || Path.GetFileName(nombre) != nombre)
            {
>>>>>>> dev
                logger.LogWarning("Se ha rechazado una ruta de imagen no válida: {Ruta}", rutaPublica);
                return false;
            }

            var carpeta = Path.GetFullPath(Path.Combine(RootWeb(), "uploads", "funkos"));
            var fisica = Path.GetFullPath(Path.Combine(carpeta, nombre));
<<<<<<< HEAD
            if (!fisica.StartsWith(carpeta + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) {
=======
            if (!fisica.StartsWith(carpeta + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
>>>>>>> dev
                logger.LogWarning("Se ha rechazado un borrado fuera del almacén: {Ruta}", rutaPublica);
                return false;
            }

<<<<<<< HEAD
            if (!File.Exists(fisica)) return false;
=======
            if (!File.Exists(fisica))
                return false;
>>>>>>> dev

            File.Delete(fisica);
            logger.LogInformation("Imagen eliminada del almacén: {Ruta}", rutaPublica);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
<<<<<<< HEAD
                                       or NotSupportedException) {
=======
                                       or NotSupportedException)
        {
>>>>>>> dev
            logger.LogError(ex, "No se pudo eliminar la imagen {Ruta}", rutaPublica);
            return false;
        }
    }

    /// <summary>
    ///     Comprueba la firma de los primeros bytes contra la extensión declarada.
    /// </summary>
    /// <param name="archivo">Imagen subida.</param>
    /// <param name="extension">Extensión declarada, en minúsculas.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>True si la firma corresponde al formato.</returns>
    private static async Task<bool> FirmaValidaAsync(IFormFile archivo, string extension,
<<<<<<< HEAD
        CancellationToken cancellationToken) {
=======
        CancellationToken cancellationToken)
    {
>>>>>>> dev
        await using var lectura = archivo.OpenReadStream();
        var cabecera = new byte[8];
        var leidos = await lectura.ReadAsync(cabecera.AsMemory(0, 8), cancellationToken);

<<<<<<< HEAD
        return extension switch {
=======
        return extension switch
        {
>>>>>>> dev
            ".jpg" or ".jpeg" => leidos >= 3 && cabecera[0] == 0xFF && cabecera[1] == 0xD8 && cabecera[2] == 0xFF,
            ".png" => leidos >= 8 && cabecera[0] == 0x89 && cabecera[1] == 0x50 && cabecera[2] == 0x4E &&
                      cabecera[3] == 0x47 && cabecera[4] == 0x0D && cabecera[5] == 0x0A && cabecera[6] == 0x1A &&
                      cabecera[7] == 0x0A,
            ".gif" => leidos >= 6 && cabecera[0] == 'G' && cabecera[1] == 'I' && cabecera[2] == 'F' &&
                      cabecera[3] == '8' && (cabecera[4] == '7' || cabecera[4] == '9') && cabecera[5] == 'a',
            _ => false
        };
    }

    /// <summary>Devuelve la raíz wwwroot de la visión que ejecuta el servicio.</summary>
    /// <returns>La ruta física de wwwroot.</returns>
<<<<<<< HEAD
    private string RootWeb() {
=======
    private string RootWeb()
    {
>>>>>>> dev
        return Path.GetFullPath(env.WebRootPath);
    }

    /// <summary>
    ///     Deja el nombre del fichero reducido a letras y números, para que no viajen
    ///     separadores de ruta ni caracteres raros desde el cliente.
    /// </summary>
    /// <param name="nombre">Nombre original, sin extensión.</param>
    /// <returns>El nombre saneado.</returns>
<<<<<<< HEAD
    private static string Sanea(string nombre) {
=======
    private static string Sanea(string nombre)
    {
>>>>>>> dev
        var limpio = new string(nombre.ToLowerInvariant()
            .Where(c => char.IsLetterOrDigit(c) || c is '-' or '_')
            .ToArray());

        return string.IsNullOrWhiteSpace(limpio) ? "funko" : limpio;
    }
}