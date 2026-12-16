using FluentAssertions;
using FunkoApp.Shared.Dtos;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using FunkoApp.Shared.ViewModels;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.ViewModels;

/// <summary>
/// Tests unitarios del ViewModel del formulario (<see cref="AltaViewModel"/>).
/// Es una clase pura: se prueba con objetos reales, sin dobles de prueba.
/// Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class AltaViewModelTests
{
    [Test]
    public void ToEntity_TextosConEspacios_LosRecorta()
    {
        // Arrange
        var modelo = new AltaViewModel
        {
            Nombre = "  Batman  ",
<<<<<<< HEAD
            Categoria = Categoria.Dc,
=======
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
>>>>>>> dev
            Anio = 2024,
            PrecioReferencia = 19.99m
        };

        // Act
        var entidad = modelo.ToEntity();

        // Assert
        entidad.Nombre.Should().Be("Batman");
    }

    [Test]
    public void ToEntity_SinImagen_DejaLaImagenEnNull()
    {
        // Arrange: el campo oculto del formulario llega vacío cuando no hay imagen.
        var modelo = new AltaViewModel
        {
            Nombre = "Batman",
<<<<<<< HEAD
            Categoria = Categoria.Dc,
=======
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
>>>>>>> dev
            Anio = 2024,
            PrecioReferencia = 19.99m,
            Imagen = "   "
        };

        // Act
        var entidad = modelo.ToEntity();

        // Assert
        entidad.Imagen.Should().BeNull("una cadena vacía no es una ruta de imagen");
    }

    [Test]
    public void ToEntity_ConImagen_LaConserva()
    {
        // Arrange
        var modelo = new AltaViewModel
        {
            Nombre = "Batman",
<<<<<<< HEAD
            Categoria = Categoria.Dc,
=======
            CategoriaCatalogoId = 1,
            ProveedorId = "64b000000000000000000001",
>>>>>>> dev
            Anio = 2024,
            PrecioReferencia = 19.99m,
            Imagen = " /images/batman.svg "
        };

        // Act
        var entidad = modelo.ToEntity();

        // Assert
        entidad.Imagen.Should().Be("/images/batman.svg");
    }

    [Test]
    public void ToFormViewModel_FunkoExistente_PrecargaTodosLosCampos()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new FunkoDto(7, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, true)
=======
        var funko = new FunkoDto(7, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, true)
>>>>>>> dev
        {
            Etiquetas = ["oferta", "top ventas"]
        };

        // Act
        var modelo = new AltaViewModel().ToFormViewModel(funko);

        // Assert
        modelo.Id.Should().Be(7);
        modelo.Nombre.Should().Be("Batman");
<<<<<<< HEAD
        modelo.Categoria.Should().Be(Categoria.Dc);
=======
        modelo.CategoriaCatalogoId.Should().Be(1);
        modelo.ProveedorId.Should().Be("64b000000000000000000001");
>>>>>>> dev
        modelo.Anio.Should().Be(2024);
        modelo.PrecioReferencia.Should().Be(19.99m);
        modelo.Imagen.Should().Be("/images/batman.svg");
        modelo.EsNovedad.Should().BeTrue();
        modelo.Etiquetas.Should().Equal("oferta", "top ventas");
    }

    [TestCase(0, false, "Añadir un Funko")]
    [TestCase(5, true, "Editar Funko")]
    public void TituloYEsEdicion_SegunElId_DeLaFormaEsperada(long id, bool esEdicionEsperado, string tituloEsperado)
    {
        // Arrange
        var modelo = new AltaViewModel { Id = id };

        // Act & Assert
        modelo.EsEdicion.Should().Be(esEdicionEsperado);
        modelo.Titulo.Should().Be(tituloEsperado);
    }
}
