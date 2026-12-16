using FunkoApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>Inserta las categorías de catálogo utilizadas por el seeder de Funkos.</summary>
public class CategoriaSeeder(AppDbContext db)
{
    private static readonly string[] Nombres =
    [
        "Videojuegos", "Películas", "Series", "Anime",
        "Cómics", "Música", "Deportes", "Tecnología"
    ];

    public async Task SeedAsync()
    {
        foreach (var nombre in Nombres)
        {
            var existe = await db.Categorias.AnyAsync(x => x.Nombre == nombre);
            if (!existe)
                db.Categorias.Add(new CategoriaCatalogo { Nombre = nombre });
        }

        await db.SaveChangesAsync();
    }
}
