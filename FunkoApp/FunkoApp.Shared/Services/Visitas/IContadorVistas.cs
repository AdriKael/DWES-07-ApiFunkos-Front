namespace FunkoApp.Shared.Services.Visitas;

/// <summary>
/// Contador de vistas de los funkos: un dato que es de todos los visitantes,
/// no de ninguno en particular (punto 17.5.1: el recuento de reproducciones de un
/// vídeo es de todos). Vive como servicio único de la aplicación y cada ficha de
/// funko le suma una vista cuando se muestra.
/// </summary>
public interface IContadorVistas
{
    /// <summary>
    /// Suma una vista al funko y devuelve el total acumulado.
    /// </summary>
    /// <param name="funkoId">Identificador del funko visto.</param>
    /// <returns>Las vistas que lleva ese funko, contando la que acaba de sumarse.</returns>
    int Incrementar(long funkoId);

    /// <summary>
    /// Consulta las vistas de un funko sin sumar nada.
    /// </summary>
    /// <param name="funkoId">Identificador del funko.</param>
    /// <returns>Las vistas que lleva ese funko (0 si nadie lo ha visto).</returns>
    int De(long funkoId);
}
