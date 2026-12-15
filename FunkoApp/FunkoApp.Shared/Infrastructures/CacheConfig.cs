namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de la caché en memoria del proceso (punto 21, tarea 13 de la práctica).
/// El almacén clave-valor lo usan los servicios con cálculos que no merece la pena
/// repetir, como el de precios, siempre con su caducidad.
/// </summary>
public static class CacheConfig
{
    /// <summary>
    /// Registra la caché en memoria del proceso.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddCaching(this IServiceCollection services)
    {
        services.AddMemoryCache();
        return services;
    }
}
