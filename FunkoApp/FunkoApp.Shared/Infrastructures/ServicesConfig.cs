using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Cart;
using FunkoApp.Shared.Services.Storage;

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
        return services;
    }
}
