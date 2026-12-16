using FluentAssertions;
using FunkoApp.Shared.Data;
using FunkoApp.Shared.Models;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
using FunkoApp.Shared.Services;
using Microsoft.EntityFrameworkCore;
=======
using FunkoApp.Shared.Repositories.Implementations;
using FunkoApp.Shared.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
>>>>>>> dev
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Services;

/// <summary>
<<<<<<< HEAD
/// Tests unitarios del servicio del catálogo (<see cref="FunkoService"/>).
/// Se prueban contra un AppDbContext real sobre EF Core InMemory, como el
/// ProductosWeb.Test del ejemplo 03-ProductosFormularios: el servicio trabaja con el
/// contexto y no con un repositorio, así que el doble de prueba es la propia base en
/// memoria. Cada test monta su base con nombre propio (F.I.R.S.T.: independientes y
/// repetibles) y sigue el patrón AAA.
=======
///     Tests unitarios del servicio del catálogo (<see cref="FunkoService" />).
///     Se prueban contra un AppDbContext real sobre EF Core InMemory, como el
///     ProductosWeb.Test del ejemplo 03-ProductosFormularios: el servicio trabaja con el
///     contexto y no con un repositorio, así que el doble de prueba es la propia base en
///     memoria. Cada test monta su base con nombre propio (F.I.R.S.T.: independientes y
///     repetibles) y sigue el patrón AAA.
>>>>>>> dev
/// </summary>
[TestFixture]
[Category("Unit")]
public class FunkoServiceTests
{
<<<<<<< HEAD
    private AppDbContext _context = null!;
    private FunkoService _servicio = null!;
    private string _nombreBase = string.Empty;

=======
>>>>>>> dev
    [SetUp]
    public void SetUp()
    {
        // Base en memoria con nombre único: cada test parte de un catálogo vacío
        // y nada de lo que haga puede verse en los demás.
        _nombreBase = $"funkos-test-{Guid.NewGuid()}";
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(_nombreBase)
            .Options;

        _context = new AppDbContext(opciones);
<<<<<<< HEAD
        _servicio = new FunkoService(_context, NullLogger<FunkoService>.Instance);
=======
        _context.Categorias.AddRange(new CategoriaCatalogo { Id = 1, Nombre = "DC" },
            new CategoriaCatalogo { Id = 2, Nombre = "Marvel" }, new CategoriaCatalogo { Id = 3, Nombre = "Cine" });
        _context.SaveChanges();
        var services = new ServiceCollection();
        services.AddDistributedMemoryCache();
        _provider = services.BuildServiceProvider();
        _servicio = new FunkoService(new FunkoRepository(_context),
            _provider.GetRequiredService<IDistributedCache>(), NullLogger<FunkoService>.Instance);
>>>>>>> dev
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
<<<<<<< HEAD
    }

=======
        _provider.Dispose();
    }

    private AppDbContext _context = null!;
    private ServiceProvider _provider = null!;
    private FunkoService _servicio = null!;
    private string _nombreBase = string.Empty;

>>>>>>> dev
    [Test]
    public async Task GetAllAsync_ConFunkos_DevuelveTodosOrdenadosPorNombre()
    {
        // Arrange
<<<<<<< HEAD
        _context.Funkos.Add(new Funko { Nombre = "Zeta", Categoria = Categoria.Marvel, Anio = 2024, PrecioReferencia = 10m });
        _context.Funkos.Add(new Funko { Nombre = "Alfa", Categoria = Categoria.Dc, Anio = 2023, PrecioReferencia = 20m });
=======
        _context.Funkos.Add(new Funko
        {
            Nombre = "Zeta",
            CategoriaCatalogoId = 2,
            ProveedorId = "64b000000000000000000001",
            Anio = 2024,
            PrecioReferencia = 10m
        });
        _context.Funkos.Add(new Funko
        {
            Nombre = "Alfa",
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
            Anio = 2023,
            PrecioReferencia = 20m
        });
>>>>>>> dev
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _servicio.GetAllAsync();

        // Assert
        resultado.Should().HaveCount(2);
        resultado.Select(f => f.Nombre).Should().ContainInOrder("Alfa", "Zeta");
    }

    [Test]
    public async Task GetByIdAsync_FunkoExistente_DevuelveSuFunko()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new Funko { Nombre = "Batman", Categoria = Categoria.Dc, Anio = 2024, PrecioReferencia = 19.99m };
=======
        var funko = new Funko
        {
            Nombre = "Batman",
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
            Anio = 2024,
            PrecioReferencia = 19.99m
        };
>>>>>>> dev
        _context.Funkos.Add(funko);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _servicio.GetByIdAsync(funko.Id);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(funko.Id);
        resultado.Nombre.Should().Be("Batman");
        resultado.PrecioReferencia.Should().Be(19.99m);
    }

    [Test]
    public async Task GetByIdAsync_FunkoNoExistente_DevuelveNull()
    {
        // Arrange (la base está vacía)

        // Act
        var resultado = await _servicio.GetByIdAsync(999);

        // Assert
        resultado.Should().BeNull();
    }

    [Test]
    public async Task CreateAsync_NombreLibre_DevuelveElFunkoCreado()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new Funko { Nombre = "Spider-Man", Categoria = Categoria.Marvel, Anio = 2025, PrecioReferencia = 24.99m };
=======
        var funko = new Funko
        {
            Nombre = "Spider-Man",
            CategoriaCatalogoId = 2,
            ProveedorId = "64b000000000000000000001",
            Anio = 2025,
            PrecioReferencia = 24.99m
        };
>>>>>>> dev

        // Act
        var resultado = await _servicio.CreateAsync(funko);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Nombre.Should().Be("Spider-Man");
        resultado.Activo.Should().BeTrue();
        (await _context.Funkos.CountAsync()).Should().Be(1);
    }

    [Test]
    public async Task CreateAsync_NombreDuplicado_DevuelveNull()
    {
        // Arrange
<<<<<<< HEAD
        _context.Funkos.Add(new Funko { Nombre = "Spider-Man", Categoria = Categoria.Marvel, Anio = 2025, PrecioReferencia = 24.99m });
=======
        _context.Funkos.Add(new Funko
        {
            Nombre = "Spider-Man",
            CategoriaCatalogoId = 2,
            ProveedorId = "64b000000000000000000001",
            Anio = 2025,
            PrecioReferencia = 24.99m
        });
>>>>>>> dev
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _servicio.CreateAsync(new Funko
        {
            Nombre = "Spider-Man",
<<<<<<< HEAD
            Categoria = Categoria.Marvel,
=======
            CategoriaCatalogoId = 2,
            ProveedorId = "64b000000000000000000001",
>>>>>>> dev
            Anio = 2026,
            PrecioReferencia = 29.99m
        });

        // Assert
        resultado.Should().BeNull("el nombre ya existe y el índice único no lo permite");
        (await _context.Funkos.CountAsync()).Should().Be(1, "el duplicado no debe guardarse");
    }

    [Test]
    public async Task UpdateAsync_FunkoExistente_AplicaLosCambiosSinTocarLaBajaLogica()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new Funko { Nombre = "Batman", Categoria = Categoria.Dc, Anio = 2024, PrecioReferencia = 19.99m };
=======
        var funko = new Funko
        {
            Nombre = "Batman",
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
            Anio = 2024,
            PrecioReferencia = 19.99m
        };
>>>>>>> dev
        _context.Funkos.Add(funko);
        await _context.SaveChangesAsync();

        var cambios = new Funko
        {
            Nombre = "Batman Renacido",
<<<<<<< HEAD
            Categoria = Categoria.Cine,
=======
            CategoriaCatalogoId = 3,
            ProveedorId = "64b000000000000000000001",
>>>>>>> dev
            Anio = 2025,
            PrecioReferencia = 21.50m,
            EsNovedad = true,
            Etiquetas = ["oferta"],
            Activo = false // el servicio no debe hacer caso a esto
        };

        // Act
        var resultado = await _servicio.UpdateAsync(funko.Id, cambios);

        // Assert
        resultado.Should().NotBeNull();
        resultado!.Nombre.Should().Be("Batman Renacido");
        resultado.Anio.Should().Be(2025);
        resultado.PrecioReferencia.Should().Be(21.50m);
        resultado.EsNovedad.Should().BeTrue();
        resultado.Etiquetas.Should().ContainSingle().Which.Should().Be("oferta");

        // La baja lógica solo la hace DeleteAsync: el registro guardado sigue activo.
        var guardado = await _context.Funkos.AsNoTracking().SingleAsync(f => f.Id == funko.Id);
        guardado.Activo.Should().BeTrue("UpdateAsync no toca el campo Activo");
    }

    [Test]
    public async Task UpdateAsync_FunkoNoExistente_DevuelveNull()
    {
        // Arrange (la base está vacía)

        // Act
<<<<<<< HEAD
        var resultado = await _servicio.UpdateAsync(999, new Funko { Nombre = "Inventado" });
=======
        var resultado = await _servicio.UpdateAsync(999,
            new Funko { Nombre = "Inventado", CategoriaCatalogoId = 1, ProveedorId = "64b000000000000000000001" });
>>>>>>> dev

        // Assert
        resultado.Should().BeNull();
    }

    [Test]
    public async Task UpdateAsync_NombreDeOtroFunko_DevuelveNull()
    {
        // Arrange
<<<<<<< HEAD
        _context.Funkos.Add(new Funko { Nombre = "Batman", Categoria = Categoria.Dc, Anio = 2024, PrecioReferencia = 19.99m });
        _context.Funkos.Add(new Funko { Nombre = "Joker", Categoria = Categoria.Dc, Anio = 2024, PrecioReferencia = 17.99m });
        await _context.SaveChangesAsync();

        // Act: renombrar el Joker con el nombre del Batman
        var resultado = await _servicio.UpdateAsync(2, new Funko { Nombre = "Batman" });
=======
        _context.Funkos.Add(new Funko
        {
            Nombre = "Batman",
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
            Anio = 2024,
            PrecioReferencia = 19.99m
        });
        _context.Funkos.Add(new Funko
        {
            Nombre = "Joker",
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
            Anio = 2024,
            PrecioReferencia = 17.99m
        });
        await _context.SaveChangesAsync();

        // Act: renombrar el Joker con el nombre del Batman
        var resultado = await _servicio.UpdateAsync(2,
            new Funko { Nombre = "Batman", CategoriaCatalogoId = 1, ProveedorId = "64b000000000000000000001" });
>>>>>>> dev

        // Assert
        resultado.Should().BeNull("el nombre ya pertenece a otro funko");
    }

    [Test]
    public async Task DeleteAsync_FunkoExistente_DaDeBajaLogica()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new Funko { Nombre = "Batman", Categoria = Categoria.Dc, Anio = 2024, PrecioReferencia = 19.99m };
=======
        var funko = new Funko
        {
            Nombre = "Batman",
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
            Anio = 2024,
            PrecioReferencia = 19.99m
        };
>>>>>>> dev
        _context.Funkos.Add(funko);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _servicio.DeleteAsync(funko.Id);

        // Assert
        resultado.Should().BeTrue();

        // Comprobación con un contexto nuevo sobre el mismo almacén: lo guardado es una
        // baja lógica, el funko sigue en la base pero ya no está activo (y el tracking
        // del primer contexto no puede confundir la comprobación).
        await using var verificacion = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(_nombreBase)
            .Options);
        var guardado = await verificacion.Funkos.AsNoTracking().SingleAsync(f => f.Id == funko.Id);
        guardado.Activo.Should().BeFalse("es una baja lógica");
    }

    [Test]
    public async Task DeleteAsync_FunkoNoExistente_DevuelveFalse()
    {
        // Arrange (la base está vacía)

        // Act
        var resultado = await _servicio.DeleteAsync(999);

        // Assert
        resultado.Should().BeFalse();
    }
<<<<<<< HEAD
}
=======
}
>>>>>>> dev
