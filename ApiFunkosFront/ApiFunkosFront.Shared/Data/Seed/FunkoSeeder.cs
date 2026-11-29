using ApiFunkosFront.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ApiFunkosFront.Data.Seed;

public static class FunkoSeeder {
    public static async Task SeedAsync(IServiceProvider serviceProvider) {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var administrador = await context.Usuarios
            .FirstOrDefaultAsync(u => u.Rol == "Administrador");

        if (administrador is null)
            throw new InvalidOperationException("No existe un administrador inicial.");

        var categorias = await context.Categorias.ToDictionaryAsync(c => c.Nombre);

        var datosIniciales = new[] {
            // VIDEOJUEGOS
            new Funko {
                Nombre = "Geralt de Rivia",
                CategoriaId = categorias["Videojuegos"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 12,
                Precio = 17.99m,
                Imagen = "/uploads/funkos/geralt.jpg"
            },
            new Funko {
                Nombre = "Kratos",
                CategoriaId = categorias["Videojuegos"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 9,
                Precio = 19.99m,
                Imagen = "/uploads/funkos/kratos.jpg"
            },
            new Funko {
                Nombre = "Sonic",
                CategoriaId = categorias["Videojuegos"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 18,
                Precio = 14.99m,
                Imagen = "/uploads/funkos/sonic.jpg"
            },

            // PELÍCULAS
            new Funko {
                Nombre = "Darth Vader",
                CategoriaId = categorias["Películas"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 8,
                Precio = 18.99m,
                Imagen = "/uploads/funkos/darth-vader.jpg"
            },
            new Funko {
                Nombre = "Jack Sparrow",
                CategoriaId = categorias["Películas"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 11,
                Precio = 16.99m,
                Imagen = "/uploads/funkos/jack-sparrow.jpg"
            },
            new Funko {
                Nombre = "Harry Potter",
                CategoriaId = categorias["Películas"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 14,
                Precio = 15.99m,
                Imagen = "/uploads/funkos/harry-potter.jpg"
            },

            // SERIES
            new Funko {
                Nombre = "Eleven",
                CategoriaId = categorias["Series"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 6,
                Precio = 13.99m,
                Imagen = "/uploads/funkos/eleven.jpg"
            },
            new Funko {
                Nombre = "Walter White",
                CategoriaId = categorias["Series"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 10,
                Precio = 16.99m,
                Imagen = "/uploads/funkos/walter-white.jpg"
            },
            new Funko {
                Nombre = "Wednesday Addams",
                CategoriaId = categorias["Series"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 13,
                Precio = 14.99m,
                Imagen = "/uploads/funkos/wednesday.jpg"
            },

            // ANIME
            new Funko {
                Nombre = "Naruto Uzumaki",
                CategoriaId = categorias["Anime"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 20,
                Precio = 15.99m,
                Imagen = "/uploads/funkos/naruto.jpg"
            },
            new Funko {
                Nombre = "Goku",
                CategoriaId = categorias["Anime"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 16,
                Precio = 17.99m,
                Imagen = "/uploads/funkos/goku.jpg"
            },
            new Funko {
                Nombre = "Monkey D. Luffy",
                CategoriaId = categorias["Anime"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 12,
                Precio = 16.99m,
                Imagen = "/uploads/funkos/luffy.jpg"
            },

            // CÓMICS
            new Funko {
                Nombre = "Spider-Man",
                CategoriaId = categorias["Cómics"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 15,
                Precio = 14.99m,
                Imagen = "/uploads/funkos/spider-man.jpg"
            },
            new Funko {
                Nombre = "Batman",
                CategoriaId = categorias["Cómics"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 10,
                Precio = 16.99m,
                Imagen = "/uploads/funkos/batman.jpg"
            },
            new Funko {
                Nombre = "Iron Man",
                CategoriaId = categorias["Cómics"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 0,
                Precio = 18.99m,
                Imagen = "/uploads/funkos/iron-man.jpg"
            },

            // MÚSICA
            new Funko {
                Nombre = "Freddie Mercury",
                CategoriaId = categorias["Música"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 7,
                Precio = 19.99m,
                Imagen = "/uploads/funkos/freddie-mercury.jpg"
            },
            new Funko {
                Nombre = "Michael Jackson",
                CategoriaId = categorias["Música"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 9,
                Precio = 18.99m,
                Imagen = "/uploads/funkos/michael-jackson.jpg"
            },
            new Funko {
                Nombre = "Elvis Presley",
                CategoriaId = categorias["Música"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 0,
                Precio = 17.99m,
                Imagen = "/uploads/funkos/elvis-presley.jpg"
            },

            // DEPORTES
            new Funko {
                Nombre = "Cristiano Ronaldo",
                CategoriaId = categorias["Deportes"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 0,
                Precio = 21.99m,
                Imagen = "/uploads/funkos/cristiano-ronaldo.jpg"
            },
            new Funko {
                Nombre = "Lionel Messi",
                CategoriaId = categorias["Deportes"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 0,
                Precio = 21.99m,
                Imagen = "/uploads/funkos/messi.jpg"
            },
            new Funko {
                Nombre = "Michael Jordan",
                CategoriaId = categorias["Deportes"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 8,
                Precio = 19.99m,
                Imagen = "/uploads/funkos/michael-jordan.jpg"
            },

            // TECNOLOGÍA
            new Funko {
                Nombre = "Android Robot",
                CategoriaId = categorias["Tecnología"].Id,
                ProveedorId = "64b000000000000000000001",
                UsuarioId = administrador.Id,
                Stock = 0,
                Precio = 13.99m,
                Imagen = "/uploads/funkos/android-robot.jpg"
            },
            new Funko {
                Nombre = "Steve Jobs",
                CategoriaId = categorias["Tecnología"].Id,
                ProveedorId = "64b000000000000000000002",
                UsuarioId = administrador.Id,
                Stock = 0,
                Precio = 22.99m,
                Imagen = "/uploads/funkos/steve-jobs.jpg"
            },
            new Funko {
                Nombre = "R2-D2",
                CategoriaId = categorias["Tecnología"].Id,
                ProveedorId = "64b000000000000000000003",
                UsuarioId = administrador.Id,
                Stock = 11,
                Precio = 16.99m,
                Imagen = "/uploads/funkos/r2-d2.jpg"
            }
        };

        foreach (var funko in datosIniciales) {
            var existe = await context.Funkos
                .AnyAsync(f => f.Nombre.ToLower() == funko.Nombre.ToLower());

            if (!existe)
                await context.Funkos.AddAsync(funko);
        }

        await context.SaveChangesAsync();
    }
}