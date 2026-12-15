using FunkoApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>
///     Catálogo inicial completo. Cada Funko declara explícitamente su categoría PostgreSQL
///     y su proveedor MongoDB; los identificadores de proveedor coinciden con ProveedorSeeder.
/// </summary>
public class FunkoSeeder(AppDbContext context, ILogger<FunkoSeeder> logger)
{
    public async Task SeedAsync()
    {
        if (await context.Funkos.AnyAsync())
            return;

        var categorias = await context.Categorias.ToDictionaryAsync(x => x.Nombre);
        var c = ProveedorSeeder.GrupoCladellasId;
        var e = ProveedorSeeder.ExtendedPlayId;
        var k = ProveedorSeeder.KilumioId;

        Funko Crear(string nombre, string categoria, string proveedor, int anio,
            decimal precio, int stock, string imagen, bool novedad = false)
        {
            return new Funko
            {
                Nombre = nombre,
                CategoriaCatalogoId = categorias[categoria].Id,
                ProveedorId = proveedor,
                Anio = anio,
                PrecioReferencia = precio,
                Stock = stock,
                Imagen = imagen,
                EsNovedad = novedad,
                Etiquetas = novedad ? ["novedad"] : []
            };
        }

        logger.LogInformation("Sembrando el catálogo completo de Funkos");
        context.Funkos.AddRange(
            // VIDEOJUEGOS
            Crear("Geralt de Rivia", "Videojuegos", e, 2025, 17.99m, 12, "/images/geralt.jpg", true),
            Crear("Kratos", "Videojuegos", c, 2024, 19.99m, 9, "/images/kratos.jpg", true),
            Crear("Sonic", "Videojuegos", k, 2020, 14.99m, 18, "/images/sonic.jpg"),
            // PELÍCULAS
            Crear("Darth Vader", "Películas", c, 2015, 18.99m, 8, "/images/darth-vader.jpg"),
            Crear("Jack Sparrow", "Películas", e, 2019, 16.99m, 11, "/images/jack-sparrow.jpg"),
            Crear("Harry Potter", "Películas", k, 2021, 15.99m, 14, "/images/harry-potter.jpg"),
            // SERIES
            Crear("Eleven", "Series", k, 2024, 13.99m, 6, "/images/eleven.jpg", true),
            Crear("Walter White", "Series", c, 2023, 16.99m, 10, "/images/walter-white.jpg"),
            Crear("Wednesday Addams", "Series", e, 2024, 14.99m, 13, "/images/wednesday.jpg", true),
            // ANIME
            Crear("Naruto Uzumaki", "Anime", k, 2022, 15.99m, 20, "/images/naruto.jpg"),
            Crear("Goku", "Anime", c, 2022, 17.99m, 16, "/images/goku.jpg"),
            Crear("Monkey D. Luffy", "Anime", e, 2025, 16.99m, 12, "/images/luffy.jpg", true),
            // CÓMICS
            Crear("Spider-Man", "Cómics", c, 2024, 14.99m, 15, "/images/spider-man.jpg", true),
            Crear("Batman", "Cómics", e, 2023, 16.99m, 10, "/images/funko-sin-imagen.svg"),
            Crear("Iron Man", "Cómics", k, 2023, 18.99m, 0, "/images/iron-man.jpg"),
            // MÚSICA
            Crear("Freddie Mercury", "Música", c, 2023, 19.99m, 7, "/images/freddie-mercury.jpg"),
            Crear("Michael Jackson", "Música", e, 2020, 18.99m, 9, "/images/michael-jackson.jpg"),
            Crear("Elvis Presley", "Música", k, 2020, 17.99m, 0, "/images/elvis-presley.jpg"),
            // DEPORTES
            Crear("Cristiano Ronaldo", "Deportes", c, 2025, 21.99m, 0, "/images/cristiano-ronaldo.jpg", true),
            Crear("Lionel Messi", "Deportes", e, 2022, 21.99m, 0, "/images/messi.jpg"),
            Crear("Michael Jordan", "Deportes", k, 2022, 19.99m, 8, "/images/michael-jordan.jpg"),
            // TECNOLOGÍA
            Crear("Android Robot", "Tecnología", c, 2021, 13.99m, 0, "/images/android-robot.jpg"),
            Crear("Steve Jobs", "Tecnología", e, 2020, 22.99m, 0, "/images/steve-jobs.jpg"),
            Crear("R2-D2", "Tecnología", k, 2019, 16.99m, 11, "/images/r2-d2.jpg")
        );

        await context.SaveChangesAsync();
        logger.LogInformation("Catálogo sembrado: {Total} Funkos con categoría y proveedor", 24);
    }
}