using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Cart;
using FunkoApp.Shared.Services.Precios;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.Services.Visitas;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de servicios de negocio.
/// </summary>
public static class ServicesConfig
{
    /// <summary>
    /// Registra los servicios del catálogo en el contenedor de dependencias.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IFunkoService, FunkoService>();
        services.AddScoped<IStorageService, StorageService>();
        services.AddScoped<ICartService, CartService>();

        // El contador de vistas es un dato compartido de toda la aplicación (punto 17.5.1):
        // una sola instancia, la misma para todas las peticiones.
        services.AddSingleton<IContadorVistas, ContadorVistas>();

        // El servicio de precios lleva sus contadores y su caché (punto 21.2.1): una sola
        // instancia, la misma para todas las peticiones, como el contador de vistas.
        services.AddSingleton<IPrecioService, PrecioService>();
        return services;
    }
}
