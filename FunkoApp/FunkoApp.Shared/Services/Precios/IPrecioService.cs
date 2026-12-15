using FunkoApp.Shared.Dtos;

namespace FunkoApp.Shared.Services.Precios;

/// <summary>
/// Servicio de precios: calcula el precio con IVA de un funko y lo sirve mientras vive
/// su caducidad en la caché en memoria, para no repetir el cálculo en cada petición
/// (punto 21.2.1, tarea 13 de la práctica).
/// </summary>
public interface IPrecioService
{
    /// <summary>
    /// Precio con IVA del funko, ya calculado con el redondeo a céntimos.
    /// </summary>
    /// <param name="funko">Funko cuyo precio se calcula.</param>
    /// <param name="ct">Token de cancelación de la petición.</param>
    /// <returns>El precio con IVA.</returns>
    Task<decimal> PrecioConIvaAsync(FunkoDto funko, CancellationToken ct = default);

    /// <summary>
    /// Línea de contadores (peticiones y cálculos) de las comprobaciones: dos peticiones
    /// se ven como un solo cálculo.
    /// </summary>
    string Linea { get; }
}
