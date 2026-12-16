using FunkoApp.Shared.Models;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>
<<<<<<< HEAD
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
                Stock = 8,
                Imagen = "/images/funko-sin-imagen.svg",
                Etiquetas = ["clásico"]
            },
            new Funko {
                Nombre = "Iron Man",
                Categoria = Categoria.Marvel,
                Anio = 2023,
                PrecioReferencia = 18.99m,
                Stock = 0,
                Imagen = "/images/iron-man.jpg"
            },
            new Funko
            {
                Nombre = "Spider-Man",
                Categoria = Categoria.Marvel,
                Anio = 2024,
                PrecioReferencia = 22.95m,
                Stock = 12,
                Imagen = "/images/spider-man.jpg",
                Etiquetas = ["novedad"],
                EsNovedad = true
            },
            new Funko {
                Nombre = "Naruto Uzumaki",
                Categoria = Categoria.Anime,
                Anio = 2022,
                PrecioReferencia = 15.99m,
                Stock = 20,
                Imagen = "/images/naruto.jpg"
            },
            new Funko {
                Nombre = "Monkey D. Luffy",
                Categoria = Categoria.Anime,
                Anio = 2025,
                PrecioReferencia = 16.99m,
                Stock = 12,
                Imagen = "/images/luffy.jpg",
                EsNovedad = true
            },
            new Funko
            {
                Nombre = "Goku",
                Categoria = Categoria.Anime,
                Anio = 2022,
                PrecioReferencia = 27.50m,
                Stock = 6,
                Imagen = "/images/goku.jpg"
            },
            new Funko {
                Nombre = "Darth Vader",
                Categoria = Categoria.Cine,
                Anio = 2015,
                PrecioReferencia = 68.99m,
                Stock = 2,
                Imagen = "/images/darth-vader.jpg"
            },
            new Funko {
                Nombre = "Jack Sparrow",
                Categoria = Categoria.Cine,
                Anio = 2019,
                PrecioReferencia = 16.99m,
                Stock = 11,
                Imagen = "/images/jack-sparrow.jpg"
            },
            new Funko
            {
                Nombre = "Harry Potter",
                Categoria = Categoria.Cine,
                Anio = 2021,
                PrecioReferencia = 19.95m,
                Stock = 10,
                Imagen = "/images/harry-potter.jpg",
                Etiquetas = ["oferta"]
            },
            new Funko {
                Nombre = "Walter White",
                Categoria = Categoria.Series,
                Anio = 2023,
                PrecioReferencia = 16.99m,
                Stock = 10,
                Imagen = "/images/walter-white.jpg"
            },
            new Funko {
                Nombre = "Wednesday Addams",
                Categoria = Categoria.Series,
                Anio = 2024,
                PrecioReferencia = 14.99m,
                Stock = 13,
                Imagen = "/images/wednesday.jpg",
                EsNovedad = true
            },
            new Funko
            {
                Nombre = "Eleven",
                Categoria = Categoria.Series,
                Anio = 2024,
                PrecioReferencia = 25.95m,
                Stock = 5,
                Imagen = "/images/eleven.jpg",
                EsNovedad = true
            },
            new Funko {
                Nombre = "Geralt de Rivia",
                Categoria = Categoria.Videojuegos,
                Anio = 2025,
                PrecioReferencia = 17.99m,
                Stock = 12,
                Imagen = "/images/geralt.jpg",
                EsNovedad = true
            },
            new Funko {
                Nombre = "Kratos",
                Categoria = Categoria.Videojuegos,
                Anio = 2024,
                PrecioReferencia = 19.99m,
                Stock = 9,
                Imagen = "/images/kratos.jpg",
                EsNovedad = true
            },
            new Funko
            {
                Nombre = "Sonic",
                Categoria = Categoria.Videojuegos,
                Anio = 2020,
                PrecioReferencia = 18.95m,
                Stock = 9,
                Imagen = "/images/sonic.jpg"
            },
            new Funko {
                Nombre = "Michael Jackson",
                Categoria = Categoria.Musica,
                Anio = 2020,
                PrecioReferencia = 18.99m,
                Stock = 9,
                Imagen = "/images/michael-jackson.jpg"
            },
            new Funko {
                Nombre = "Elvis Presley",
                Categoria = Categoria.Musica,
                Anio = 2020,
                PrecioReferencia = 17.99m,
                Stock = 0,
                Imagen = "/images/elvis-presley.jpg"
            },
            new Funko
            {
                Nombre = "Freddie Mercury",
                Categoria = Categoria.Musica,
                Anio = 2023,
                PrecioReferencia = 29.95m,
                Stock = 4,
                Imagen = "/images/freddie-mercury.jpg",
                Etiquetas = ["top ventas"]
            },
            new Funko {
                Nombre = "Lionel Messi",
                Categoria = Categoria.Deportes,
                Anio = 2022,
                PrecioReferencia = 21.99m,
                Stock = 0,
                Imagen = "/images/messi.jpg"
            },
            new Funko {
                Nombre = "Michael Jordan",
                Categoria = Categoria.Deportes,
                Anio = 2022,
                PrecioReferencia = 19.99m,
                Stock = 8,
                Imagen = "/images/michael-jordan.jpg"
            },
            new Funko
            {
                Nombre = "Cristiano Ronaldo",
                Categoria = Categoria.Deportes,
                Anio = 2025,
                PrecioReferencia = 34.95m,
                Stock = 7,
                Imagen = "/images/cristiano-ronaldo.jpg",
                EsNovedad = true
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Catálogo sembrado con 8 funkos");
    }
}
=======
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
>>>>>>> dev
