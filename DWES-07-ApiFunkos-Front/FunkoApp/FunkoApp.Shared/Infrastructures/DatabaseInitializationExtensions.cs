using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Extensiones de inicialización de la base de datos.
/// El patrón es el del ejemplo de clase: una extensión de WebApplication que crea su propio
/// scope, comprueba el esquema y resuelve el seeder desde ahí.
/// </summary>
public static class DatabaseInitializationExtensions
{
    /// <summary>
    /// Crea (o recrea) la base de datos y la siembra si hace falta.
    /// Development: la base en memoria nace vacía en cada arranque, así que la semilla
    /// deja siempre los mismos datos de partida conocidos.
    /// Cualquier otro entorno: crea el esquema si no existe y no siembra nada.
    /// </summary>
    /// <param name="app">Aplicación construida.</param>
    /// <param name="isDevelopment">Si el entorno actual es Development.</param>
    /// <returns>Tarea asíncrona.</returns>
    public static async Task InitializeDatabaseAsync(this WebApplication app, bool isDevelopment)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (isDevelopment)
        {
            await context.Database.EnsureDeletedAsync();
        }

        await context.Database.EnsureCreatedAsync();

        if (isDevelopment)
        {
            // Primero los usuarios: la tienda tiene dueños con rol Admin.
            var usuarios = scope.ServiceProvider.GetRequiredService<UserSeeder>();
            await usuarios.SeedAsync();

            var seeder = scope.ServiceProvider.GetRequiredService<FunkoSeeder>();
            await seeder.SeedAsync();
        }
    }
}
