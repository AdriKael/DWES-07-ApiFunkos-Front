using FunkoApp.Shared.Models;
using FunkoApp.Shared.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>
/// Semilla del catálogo de funkos.
/// Es una clase inyectable con un <c>SeedAsync()</c> y no un método estático: así puede usar
/// el contexto y el logger como cualquier otro servicio, y se puede sustituir en los tests.
/// La resuelve DatabaseInitializationExtensions justo después de crear el esquema.
/// </summary>
/// <param name="context">Contexto de la base de datos.</param>
/// <param name="logger">Logger para dejar constancia de lo que se siembra.</param>
public class FunkoSeeder(AppDbContext context, ILogger<FunkoSeeder> logger)
{
    /// <summary>
    /// Siembra el catálogo solo si está vacío: recargar la app no duplica datos.
    /// </summary>
    /// <returns>Tarea asíncrona.</returns>
    public async Task SeedAsync()
    {
        if (await context.Funkos.AnyAsync())
        {
            return;
        }

        logger.LogInformation("Siembrando el catálogo de funkos de ejemplo");

        context.Funkos.AddRange(
            new Funko
            {
                Nombre = "Batman",
                Categoria = Categoria.Dc,
                Anio = 2023,
                PrecioReferencia = 24.95m,
                Imagen = "/images/funko-sin-imagen.svg",
                Etiquetas = ["clásico"]
            },
            new Funko
            {
                Nombre = "Spider-Man",
                Categoria = Categoria.Marvel,
                Anio = 2024,
                PrecioReferencia = 22.95m,
                Imagen = "/images/funko-sin-imagen.svg",
                Etiquetas = ["novedad"],
                EsNovedad = true
            },
            new Funko
            {
                Nombre = "Goku",
                Categoria = Categoria.Anime,
                Anio = 2022,
                PrecioReferencia = 27.50m,
                Imagen = "/images/funko-sin-imagen.svg"
            },
            new Funko
            {
                Nombre = "Harry Potter",
                Categoria = Categoria.Cine,
                Anio = 2021,
                PrecioReferencia = 19.95m,
                Imagen = "/images/funko-sin-imagen.svg",
                Etiquetas = ["oferta"]
            },
            new Funko
            {
                Nombre = "Eleven",
                Categoria = Categoria.Series,
                Anio = 2024,
                PrecioReferencia = 25.95m,
                Imagen = "/images/funko-sin-imagen.svg",
                EsNovedad = true
            },
            new Funko
            {
                Nombre = "Sonic",
                Categoria = Categoria.Videojuegos,
                Anio = 2020,
                PrecioReferencia = 18.95m,
                Imagen = "/images/funko-sin-imagen.svg"
            },
            new Funko
            {
                Nombre = "Freddie Mercury",
                Categoria = Categoria.Musica,
                Anio = 2023,
                PrecioReferencia = 29.95m,
                Imagen = "/images/funko-sin-imagen.svg",
                Etiquetas = ["top ventas"]
            },
            new Funko
            {
                Nombre = "Cristiano Ronaldo",
                Categoria = Categoria.Deportes,
                Anio = 2025,
                PrecioReferencia = 34.95m,
                Imagen = "/images/funko-sin-imagen.svg",
                EsNovedad = true
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Catálogo sembrado con 8 funkos");
    }
}
