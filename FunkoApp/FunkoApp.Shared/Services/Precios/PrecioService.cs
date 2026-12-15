using FunkoApp.Shared.Dtos;
using Microsoft.Extensions.Caching.Memory;

namespace FunkoApp.Shared.Services.Precios;

/// <summary>
/// Servicio de precios con caché en memoria: el precio con IVA de cada funko se calcula
/// una sola vez cada caducidad, y el contador de peticiones NO se cachea y por eso sube
/// siempre. Los dos números de la línea son la demostración del punto 21.2.1: dos
/// peticiones, un solo cálculo. Mismo patrón que el StatsService del ejemplo
/// 08-ProductosOptimizacion, aquí sobre el precio que enseña la ficha.
/// </summary>
/// <param name="cache">Almacén en memoria del proceso, registrado por CacheConfig.</param>
public sealed class PrecioService(IMemoryCache cache) : IPrecioService
{
    /// <summary>
    /// Caducidad del cálculo. Sin ella el valor se quedaría de por vida y, la primera
    /// vez que el precio cambiara, la caché empezaría a enseñar mentiras.
    /// </summary>
    private static readonly TimeSpan Caducidad = TimeSpan.FromSeconds(10);

    /// <summary>Contador de peticiones: vive fuera de la caché, así que sube siempre.</summary>
    private int _peticiones;

    /// <summary>Contador de cálculos reales: solo lo toca el delegado cuando la clave no está.</summary>
    private int _calculos;

    /// <inheritdoc />
    public async Task<decimal> PrecioConIvaAsync(FunkoDto funko, CancellationToken ct = default)
    {
        Interlocked.Increment(ref _peticiones);

        // La clave lleva el id: cada funko tiene su precio y su propia entrada.
        var clave = $"precio:{funko.Id}";

        // GetOrCreateAsync solo ejecuta el cálculo cuando la clave no está en la caché:
        // la segunda petición entra, no calcula y se lleva el mismo valor.
        return await cache.GetOrCreateAsync(clave, entrada =>
        {
            entrada.AbsoluteExpirationRelativeToNow = Caducidad;
            Interlocked.Increment(ref _calculos);

            // El cálculo del laboratorio: el precio con IVA general y redondeo a céntimos.
            return Task.FromResult(funko.PrecioFinal);
        });
    }

    /// <inheritdoc />
    public string Linea => $"peticion {_peticiones} | calculos: {_calculos}";
}
