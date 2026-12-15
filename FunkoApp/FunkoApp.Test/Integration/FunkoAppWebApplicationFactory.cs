using FunkoApp.Shared.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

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
        // La semilla del catálogo y de los usuarios solo corre en Development:
        // la app de los tests arranca como en desarrollo para partir de los datos de ejemplo.
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            // Se quita la base de datos real de la app y se registra la de los tests,
            // con nombre propio para que cada fábrica tenga su almacén (28.10).
            // El nombre se decide UNA vez: dentro del lambda cambiaría en cada scope
            // y cada petición acabaría en una base distinta.
            var nombreBase = $"funkos-test-{Guid.NewGuid():N}";
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(nombreBase));
        });
    }
}
