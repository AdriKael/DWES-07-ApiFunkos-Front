using FluentAssertions;
using FunkoApp.Shared.Mappers;
using FunkoApp.Shared.Models;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Mappers;

/// <summary>
/// Tests unitarios del mapeador de funkos (<see cref="FunkoMapper"/>).
/// Métodos de extensión puros: objetos reales, sin dobles de prueba. Patrón AAA.
/// </summary>
[TestFixture]
[Category("Unit")]
public class FunkoMapperTests
{
    [Test]
    public void ToDto_FunkoConImagen_CopiaTodosLosCampos()
    {
        // Arrange
        var funko = new Funko
        {
            Id = 3,
            Nombre = "Batman",
<<<<<<< HEAD
            Categoria = Categoria.Dc,
=======
            CategoriaCatalogoId = 1,
            CategoriaCatalogo = new CategoriaCatalogo { Id = 1, Nombre = "DC" },
            ProveedorId = "64b000000000000000000001",
>>>>>>> dev
            Anio = 2024,
            PrecioReferencia = 19.99m,
            Imagen = "/images/batman.svg",
            Activo = true,
            EsNovedad = true,
            Etiquetas = ["oferta"]
        };

        // Act
        var dto = funko.ToDto();

        // Assert
        dto.Should().NotBeNull();
        dto!.Id.Should().Be(3);
        dto.Nombre.Should().Be("Batman");
<<<<<<< HEAD
        dto.Categoria.Should().Be(Categoria.Dc);
=======
        dto.CategoriaId.Should().Be(1);
        dto.CategoriaNombre.Should().Be("DC");
>>>>>>> dev
        dto.Anio.Should().Be(2024);
        dto.PrecioReferencia.Should().Be(19.99m);
        dto.Imagen.Should().Be("/images/batman.svg");
        dto.Activo.Should().BeTrue();
        dto.EsNovedad.Should().BeTrue();
        dto.Etiquetas.Should().ContainSingle().Which.Should().Be("oferta");
    }

    [Test]
    public void ToDto_FunkoSinImagen_UsaLaImagenPorDefecto()
    {
        // Arrange
        var funko = new Funko { Id = 1, Nombre = "Sin foto", Imagen = null };

        // Act
        var dto = funko.ToDto();

        // Assert
        dto!.Imagen.Should().Be("/images/funko-sin-imagen.svg");
    }

    [Test]
    public void ToDto_FunkoNulo_DevuelveNull()
    {
        // Arrange
        Funko? funko = null;

        // Act
        var dto = funko.ToDto();

        // Assert
        dto.Should().BeNull();
    }

    [Test]
    public void ToDtoList_ConFunkos_DevuelveUnDtoPorFunko()
    {
        // Arrange
        var funkos = new List<Funko>
        {
            new() { Id = 1, Nombre = "Batman" },
            new() { Id = 2, Nombre = "Joker" }
        };

        // Act
        var lista = funkos.ToDtoList();

        // Assert
        lista.Should().HaveCount(2);
        lista.Select(f => f.Nombre).Should().Equal("Batman", "Joker");
    }
}
