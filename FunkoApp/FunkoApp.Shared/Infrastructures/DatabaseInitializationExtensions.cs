using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;
<<<<<<< HEAD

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
=======
using MongoDB.Driver;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>Inicializa PostgreSQL y MongoDB según el entorno de ejecución.</summary>
public static class DatabaseInitializationExtensions
{
    /// <summary>
    /// En Development elimina el contenido de ambas bases y lo reconstruye con seeders.
    /// En Production nunca borra datos: crea el esquema si falta y ejecuta seeders
    /// idempotentes que solo insertan datos iniciales cuando cada almacén está vacío.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app, bool isDevelopment, CancellationToken ct = default)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<AppDbContext>();
        var mongo = services.GetRequiredService<IMongoDatabase>();

        if (isDevelopment)
        {
            // Reinicio total de PostgreSQL y de la base MongoDB del catálogo.
            await context.Database.EnsureDeletedAsync(ct);
            await mongo.Client.DropDatabaseAsync(mongo.DatabaseNamespace.DatabaseName, ct);

            // Evita que Redis conserve resultados de una ejecución anterior mientras
            // Development vuelve a sembrar PostgreSQL y MongoDB.
            var cache = services.GetRequiredService<IDistributedCache>();
            foreach (var key in new[]
            {
                "catalogo:completo:funkos:v1",
                "catalogo:funkos",
                "catalogo:categorias",
                "catalogo:proveedores"
            })
            {
                await cache.RemoveAsync(key, ct);
            }
        }

        await context.Database.EnsureCreatedAsync(ct);

        // Primero proveedores: el seeder de Funkos guarda sus ObjectId como referencia.
        await ProveedorSeeder.SeedAsync(services, ct);
        await services.GetRequiredService<UserSeeder>().SeedAsync();
        await services.GetRequiredService<CategoriaSeeder>().SeedAsync();
        await services.GetRequiredService<FunkoSeeder>().SeedAsync();
>>>>>>> dev
    }
}
