using ApiFunkosFront.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ApiFunkosFront.Data.Seed;

public static class CategoriaSeeder {
    // IDs fijos para que los datos de ejemplo sean reproducibles (igual que ProveedorSeeder):
    // las pruebas y los ejemplos pueden referenciarlos siempre, aunque se recree la base de datos.
    private static readonly (string Id, string Nombre)[] _categorias = [
        ("D2M_Lk6kKe6", "Videojuegos"),
        ("p3L1cuLa5X1", "Películas"),
        ("s3R13sXk012", "Series"),
        ("4n1m3Xk0123", "Anime"),
        ("Q1CP1OJ4ASq", "Cómics"),
        ("Mu51c4Xk012", "Música"),
        ("D3p0rt3sXk1", "Deportes"),
        ("T3cn0l0g1a1", "Tecnología")
    ];

    public static async Task SeedAsync(IServiceProvider serviceProvider) {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.EnsureCreatedAsync();

        foreach (var (id, nombre) in _categorias) {
            var existe = await context.Categorias.AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower());

            if (!existe)
                await context.Categorias.AddAsync(new Categoria {
                    Id = id,
                    Nombre = nombre
                });
        }

        await context.SaveChangesAsync();
    }
}
