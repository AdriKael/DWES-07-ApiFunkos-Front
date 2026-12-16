using FunkoApp.Shared.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
<<<<<<< HEAD
using Microsoft.Extensions.DependencyInjection;
=======
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
>>>>>>> dev

namespace FunkoApp.Test.Integration;

/// <summary>
/// Fábrica de la aplicación para los tests de integración (UD02, apartado 28.10).
/// Arranca la app entera en memoria y la pega a una base EF Core InMemory propia de
/// cada fábrica, para que los tests no compartan datos entre sí. Es el mismo patrón
/// del ejemplo (ProductosAppWebApplicationFactory), adaptado a que esta solución tiene
/// DOS puntos de entrada (Razor Pages y MVC): el parámetro de tipo ancla la fábrica en
/// el ensamblado de la visión que se quiera arrancar.
/// </summary>
/// <typeparam name="TEntryPoint">Tipo público cualquiera del ensamblado a arrancar.</typeparam>
public class FunkoAppWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
{
    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
<<<<<<< HEAD
        // La semilla del catálogo y de los usuarios solo corre en Development:
        // la app de los tests arranca como en desarrollo para partir de los datos de ejemplo.
        builder.UseEnvironment("Development");
=======
        // Testing es un entorno independiente: nunca debe ejecutar el borrado total
        // de PostgreSQL/MongoDB reservado al arranque real en Development.
        builder.UseEnvironment("Testing");

        // Cada fábrica utiliza una base Mongo independiente para que los seeders
        // de integración no escriban en la base funkos de Development/Production.
        var nombreMongo = $"funkos-test-{Guid.NewGuid():N}";
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MongoDB:DatabaseName"] = nombreMongo
            }));
>>>>>>> dev

        builder.ConfigureServices(services =>
        {
            // Se quita la base de datos real de la app y se registra la de los tests,
            // con nombre propio para que cada fábrica tenga su almacén (28.10).
            // El nombre se decide UNA vez: dentro del lambda cambiaría en cada scope
            // y cada petición acabaría en una base distinta.
            var nombreBase = $"funkos-test-{Guid.NewGuid():N}";
<<<<<<< HEAD
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(nombreBase));
=======
            // AddDbContext de la aplicación registra la configuración de Npgsql
            // mediante IDbContextOptionsConfiguration. Quitar solo DbContextOptions
            // no basta: EF combinaría Npgsql e InMemory y lanzaría la excepción
            // "Only a single database provider can be registered" al crear el contexto.
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<DbContextOptions>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(nombreBase));

            // Los tests sustituyen Redis por caché en memoria: no necesitan un
            // servidor externo y prueban la misma abstracción IDistributedCache.
            services.RemoveAll<IDistributedCache>();
            services.AddDistributedMemoryCache();
>>>>>>> dev
        });
    }
}
