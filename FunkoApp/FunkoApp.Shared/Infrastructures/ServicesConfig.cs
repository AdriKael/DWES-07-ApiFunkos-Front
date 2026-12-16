using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Cart;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.Services.Visitas;
<<<<<<< HEAD
=======
using FunkoApp.Shared.Repositories.Interfaces;
using FunkoApp.Shared.Repositories.Implementations;
using FunkoApp.Shared.Services.Interfaces;
using FunkoApp.Shared.Services.Implementations;
>>>>>>> dev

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
<<<<<<< HEAD
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IFunkoService, FunkoService>();
=======
    /// <param name="configuration"></param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnection = configuration["Cache:Redis:ConnectionString"]
            ?? "localhost:6379,abortConnect=false";

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
            options.InstanceName = "FunkoApp:";
        });
        services.AddScoped<IFunkoRepository, FunkoRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IProveedorRepository, ProveedorRepository>();
        services.AddScoped<IFunkoService, FunkoService>();
        services.AddScoped<ICatalogoService, CatalogoService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProveedorService, ProveedorService>();
>>>>>>> dev
        services.AddScoped<IStorageService, StorageService>();
        services.AddScoped<ICartService, CartService>();

        // El contador de vistas es un dato compartido de toda la aplicación (punto 17.5.1):
        // una sola instancia, la misma para todas las peticiones.
        services.AddSingleton<IContadorVistas, ContadorVistas>();
        return services;
    }
}
