using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;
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
    }
}
