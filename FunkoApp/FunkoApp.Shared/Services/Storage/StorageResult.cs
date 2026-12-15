namespace FunkoApp.Shared.Services.Storage;

/// <summary>
/// Resultado de guardar un fichero: si salió bien, su ruta pública; si no, el motivo.
/// El controlador y el PageModel no abren ficheros: solo preguntan a este resultado.
/// </summary>
/// <param name="Ok">Si el fichero se guardó.</param>
/// <param name="Mensaje">Motivo del rechazo, si lo hubo.</param>
/// <param name="Ruta">Ruta pública del fichero guardado, si salió bien.</param>
public record StorageResult(bool Ok, string? Mensaje, string? Ruta)
{
    /// <summary>Resultado de éxito con la ruta pública del fichero.</summary>
    /// <param name="ruta">Ruta pública guardada.</param>
    /// <returns>El resultado de éxito.</returns>
    public static StorageResult Exito(string ruta) => new(true, null, ruta);

    /// <summary>Resultado de rechazo con el motivo.</summary>
    /// <param name="mensaje">Motivo del rechazo.</param>
    /// <returns>El resultado de rechazo.</returns>
    public static StorageResult Fallo(string mensaje) => new(false, mensaje, null);
}
