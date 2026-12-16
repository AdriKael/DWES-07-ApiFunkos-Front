using FluentAssertions;
using FunkoApp.Mvc.Controllers;
using FunkoApp.Mvc.ViewModels;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.Services.Visitas;
using FunkoApp.Shared.ViewModels;
using FunkoApp.Test.Fixtures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Controllers;

/// <summary>
/// Tests unitarios de las acciones de gestión de <see cref="FunkosController"/> (visión MVC).
/// El servicio del catálogo, el de almacenamiento y el contador de vistas van con Moq:
/// aquí se prueba la lógica del controlador (qué decide con lo que devuelven sus
/// dependencias) y se comprueba con Verify que habla con ellas como debe.
/// Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class FunkosControllerTests
{
<<<<<<< HEAD
    private Mock<IFunkoService> _servicio = null!;
=======
    private Mock<ICatalogoService> _servicio = null!;
>>>>>>> dev
    private Mock<IStorageService> _almacenamiento = null!;
    private Mock<IContadorVistas> _visitas = null!;
    private FunkosController _controlador = null!;

    [SetUp]
    public void SetUp()
    {
<<<<<<< HEAD
        _servicio = new Mock<IFunkoService>();
        _almacenamiento = new Mock<IStorageService>();
        _visitas = new Mock<IContadorVistas>();
=======
        _servicio = new Mock<ICatalogoService>();
        _almacenamiento = new Mock<IStorageService>();
        _visitas = new Mock<IContadorVistas>();
        _servicio.Setup(x => x.GetAllCategoriasAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<FunkoApp.Shared.Dtos.Categorias.CategoriaDto> { new(1, "DC") });
        _servicio.Setup(x => x.GetAllProveedoresAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<FunkoApp.Shared.Dtos.Proveedores.ProveedorDto> { new("64b000000000000000000001", "Grupo Cladellas", "contacto", "España") });
>>>>>>> dev
        _controlador = new FunkosController(
            _servicio.Object,
            _almacenamiento.Object,
            _visitas.Object,
            NullLogger<FunkosController>.Instance);

        // TempData de verdad, con un proveedor en memoria: sin él, los avisos de PRG
        // no se podrían comprobar.
        _controlador.TempData = new TempDataDictionary(new DefaultHttpContext(), new ProveedorTempDataFake());
    }

    [TearDown]
    public void TearDown()
    {
        _controlador.Dispose();
    }

    private static AltaViewModel FormularioValido(long id = 0) => new()
    {
        Id = id,
        Nombre = "Batman Renacido",
<<<<<<< HEAD
        Categoria = Categoria.Dc,
=======
        CategoriaCatalogoId = 1,
        ProveedorId = "64b000000000000000000001",
>>>>>>> dev
        Anio = 2025,
        PrecioReferencia = 21.50m
    };

    private static FunkoDto FunkoGuardado(long id = 1) =>
<<<<<<< HEAD
        new(id, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false);
=======
        new(id, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false);
>>>>>>> dev

    [Test]
    public async Task Editar_FormularioValido_LlamaAActualizarElFunko()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
=======
        _servicio.Setup(s => s.GetFunkoByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateFunkoAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync(FunkoGuardado());

        // Act
        var resultado = await _controlador.Editar(1, FormularioValido(id: 1));

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();
        _controlador.TempData["Success"].Should().Be("Funko actualizado correctamente.");

        // Verify: se actualizó exactamente el funko de la ruta y con los datos del formulario.
        _servicio.Verify(
<<<<<<< HEAD
            s => s.UpdateAsync(1, It.Is<Funko>(f => f.Nombre == "Batman Renacido" && f.PrecioReferencia == 21.50m),
=======
            s => s.UpdateFunkoAsync(1, It.Is<Funko>(f => f.Nombre == "Batman Renacido" && f.PrecioReferencia == 21.50m),
>>>>>>> dev
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Editar_ConIdDeFormularioDistinto_NoActualizaNada()
    {
        // Arrange: el Id oculto del formulario dice 2 pero la ruta dice 1.

        // Act
        var resultado = await _controlador.Editar(1, FormularioValido(id: 2));

        // Assert
        resultado.Should().BeOfType<ViewResult>("el formulario vuelve con el aviso");
        _controlador.ModelState.IsValid.Should().BeFalse();
        _controlador.ModelState[string.Empty]!.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Contain("no coincide con el de la ruta");

        // Verify: en un intento así no se puede tocar nada: ni actualizar ni guardar ficheros.
        _servicio.Verify(
<<<<<<< HEAD
            s => s.UpdateAsync(It.IsAny<long>(), It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
=======
            s => s.UpdateFunkoAsync(It.IsAny<long>(), It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
>>>>>>> dev
            Times.Never);
        _almacenamiento.Verify(
            a => a.SaveAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Editar_FunkoNoExistente_RedirigeSinActualizar()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()))
=======
        _servicio.Setup(s => s.GetFunkoByIdAsync(99, It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Editar(99, FormularioValido(id: 99));

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();
        _controlador.TempData["Error"].Should().Be("El Funko que intentas actualizar ya no existe.");

        // Verify: no se intenta actualizar lo que no existe.
        _servicio.Verify(
<<<<<<< HEAD
            s => s.UpdateAsync(It.IsAny<long>(), It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
=======
            s => s.UpdateFunkoAsync(It.IsAny<long>(), It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
>>>>>>> dev
            Times.Never);
    }

    [Test]
    public async Task Editar_NombreRepetido_RedirigeConElAviso()
    {
<<<<<<< HEAD
        // Arrange: UpdateAsync devuelve null cuando el nombre pertenece a otro funko.
        _servicio.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
=======
        // Arrange: UpdateFunkoAsync devuelve null cuando el nombre pertenece a otro funko.
        _servicio.Setup(s => s.GetFunkoByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateFunkoAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Editar(1, FormularioValido(id: 1));

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();
        _controlador.TempData["Error"].Should().Be("Ya existe otro Funko con ese nombre.");
    }

    [Test]
    public async Task Alta_NombreDuplicado_DevuelveLaVistaConElError()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Setup(s => s.CreateAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
=======
        _servicio.Setup(s => s.CreateFunkoAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Alta(FormularioValido());

        // Assert
        resultado.Should().BeOfType<ViewResult>();
        _controlador.ModelState[nameof(AltaViewModel.Nombre)]!.Errors.Should().ContainSingle()
<<<<<<< HEAD
            .Which.ErrorMessage.Should().Be("Ya existe un Funko con ese nombre.");

        // Verify: el alta se intentó una vez y no se tocó el disco (no hay imagen).
        _servicio.Verify(
            s => s.CreateAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
=======
            .Which.ErrorMessage.Should().Be("No se pudo crear el Funko. Comprueba nombre, categoría y proveedor.");

        // Verify: el alta se intentó una vez y no se tocó el disco (no hay imagen).
        _servicio.Verify(
            s => s.CreateFunkoAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
>>>>>>> dev
            Times.Once);
        _almacenamiento.Verify(
            a => a.SaveAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Baja_FunkoExistente_LlamaABorrarUnaVez()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Setup(s => s.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
=======
        _servicio.Setup(s => s.DeleteFunkoAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
>>>>>>> dev

        // Act
        var resultado = await _controlador.Baja(1);

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();

        // Verify
<<<<<<< HEAD
        _servicio.Verify(s => s.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
=======
        _servicio.Verify(s => s.DeleteFunkoAsync(1, It.IsAny<CancellationToken>()), Times.Once);
>>>>>>> dev
    }

    [Test]
    public async Task Detalle_FunkoExistente_SumaUnaVistaYDevuelveLaFicha()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>()))
=======
        _servicio.Setup(s => s.GetFunkoByIdAsync(5, It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync(FunkoGuardado(5));
        _visitas.Setup(v => v.Incrementar(5)).Returns(3);

        // Act
        var resultado = await _controlador.Detalle(5);

        // Assert
        var vista = resultado.Should().BeOfType<ViewResult>().Subject;
        var modelo = vista.Model.Should().BeOfType<FichaViewModel>().Subject;
        modelo.Vistas.Should().Be(3, "la ficha enseña el total del contador");

        // Verify: servir la ficha suma exactamente una vista de ese funko.
        _visitas.Verify(v => v.Incrementar(5), Times.Once);
    }

    [Test]
    public async Task Detalle_FunkoInexistente_DevuelveNotFound()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()))
=======
        _servicio.Setup(s => s.GetFunkoByIdAsync(99, It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Detalle(99);

        // Assert
        resultado.Should().BeOfType<NotFoundResult>();
<<<<<<< HEAD
        _servicio.Verify(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()), Times.Once);
=======
        _servicio.Verify(s => s.GetFunkoByIdAsync(99, It.IsAny<CancellationToken>()), Times.Once);
>>>>>>> dev

        // Verify: sin ficha no hay vista que contar.
        _visitas.Verify(v => v.Incrementar(It.IsAny<long>()), Times.Never);
    }

    [Test]
    public async Task Detalle_FunkoDadoDeBaja_DevuelveNotFound()
    {
        // Arrange: la baja lógica lo saca del catálogo y no tiene ficha.
<<<<<<< HEAD
        var funkoBaja = new FunkoDto(5, "Retirado", Categoria.Dc, 2024, 9.99m, "/images/x.svg", false, false);
        _servicio.Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>()))
=======
        var funkoBaja = new FunkoDto(5, "Retirado", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 9.99m, "/images/x.svg", false, false);
        _servicio.Setup(s => s.GetFunkoByIdAsync(5, It.IsAny<CancellationToken>()))
>>>>>>> dev
            .ReturnsAsync(funkoBaja);

        // Act
        var resultado = await _controlador.Detalle(5);

        // Assert
        resultado.Should().BeOfType<NotFoundResult>();
    }
}
