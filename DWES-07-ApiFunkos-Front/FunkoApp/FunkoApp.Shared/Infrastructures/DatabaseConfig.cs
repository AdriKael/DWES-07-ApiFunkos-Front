using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de la base de datos.
/// El DbContext y el seeder se registran aquí, no en Program.cs.
/// </summary>
public static class DatabaseConfig
{
    /// <summary>
    /// Registra EF Core en memoria y el seeder del catálogo.
    /// El enunciado pide EF Core InMemory como persistencia de laboratorio, así que
    /// no hay cadena de conexión ni fichero que gestionar: la base nace con la app.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("FunkoApp"));

        // Los seeders son servicios más: los resuelve la extensión de inicialización,
        // primero el de usuarios y después el del catálogo.
        services.AddScoped<UserSeeder>();
        services.AddScoped<FunkoSeeder>();

        return services;
    }
}
