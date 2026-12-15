using FluentAssertions;
using FunkoApp.Mvc.Controllers;
using FunkoApp.Mvc.ViewModels;
using FunkoApp.Shared.Config;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Infrastructures;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Models.Enums;
using FunkoApp.Shared.Services;
using FunkoApp.Shared.Services.Precios;
using FunkoApp.Shared.Services.Storage;
using FunkoApp.Shared.Services.Visitas;
using FunkoApp.Shared.ViewModels;
using FunkoApp.Test.Fixtures;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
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
    private Mock<IFunkoService> _servicio = null!;
    private Mock<IStorageService> _almacenamiento = null!;
    private Mock<IContadorVistas> _visitas = null!;
    private Mock<IPrecioService> _precios = null!;
    private Mock<IOutputCacheStore> _cacheSalida = null!;
    private FunkosController _controlador = null!;

    [SetUp]
    public void SetUp()
    {
        _servicio = new Mock<IFunkoService>();
        _almacenamiento = new Mock<IStorageService>();
        _visitas = new Mock<IContadorVistas>();
        _precios = new Mock<IPrecioService>();
        _cacheSalida = new Mock<IOutputCacheStore>();
        _controlador = new FunkosController(
            _servicio.Object,
            _almacenamiento.Object,
            _visitas.Object,
            Options.Create(new TiendaConfig { Nombre = "FunkoVerse", Moneda = "EUR", Iva = 21m }),
            _precios.Object,
            _cacheSalida.Object,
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
        Categoria = Categoria.Dc,
        Anio = 2025,
        PrecioReferencia = 21.50m
    };

    private static FunkoDto FunkoGuardado(long id = 1) =>
        new(id, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false);

    [Test]
    public async Task Editar_FormularioValido_LlamaAActualizarElFunko()
    {
        // Arrange
        _servicio.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());

        // Act
        var resultado = await _controlador.Editar(1, FormularioValido(id: 1));

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();
        _controlador.TempData["Success"].Should().Be("Funko actualizado correctamente.");

        // Verify: se actualizó exactamente el funko de la ruta y con los datos del formulario.
        _servicio.Verify(
            s => s.UpdateAsync(1, It.Is<Funko>(f => f.Nombre == "Batman Renacido" && f.PrecioReferencia == 21.50m),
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
            s => s.UpdateAsync(It.IsAny<long>(), It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _almacenamiento.Verify(
            a => a.SaveAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Editar_FunkoNoExistente_RedirigeSinActualizar()
    {
        // Arrange
        _servicio.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Editar(99, FormularioValido(id: 99));

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();
        _controlador.TempData["Error"].Should().Be("El Funko que intentas actualizar ya no existe.");

        // Verify: no se intenta actualizar lo que no existe.
        _servicio.Verify(
            s => s.UpdateAsync(It.IsAny<long>(), It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Editar_NombreRepetido_RedirigeConElAviso()
    {
        // Arrange: UpdateAsync devuelve null cuando el nombre pertenece a otro funko.
        _servicio.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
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
        _servicio.Setup(s => s.CreateAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Alta(FormularioValido());

        // Assert
        resultado.Should().BeOfType<ViewResult>();
        _controlador.ModelState[nameof(AltaViewModel.Nombre)]!.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Be("Ya existe un Funko con ese nombre.");

        // Verify: el alta se intentó una vez y no se tocó el disco (no hay imagen).
        _servicio.Verify(
            s => s.CreateAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _almacenamiento.Verify(
            a => a.SaveAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Baja_FunkoExistente_LlamaABorrarUnaVez()
    {
        // Arrange
        _servicio.Setup(s => s.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        var resultado = await _controlador.Baja(1);

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();

        // Verify
        _servicio.Verify(s => s.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task Detalle_FunkoExistente_SumaUnaVistaYDevuelveLaFicha()
    {
        // Arrange
        _servicio.Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>()))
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
        _servicio.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FunkoDto?)null);

        // Act
        var resultado = await _controlador.Detalle(99);

        // Assert
        resultado.Should().BeOfType<NotFoundResult>();
        _servicio.Verify(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>()), Times.Once);

        // Verify: sin ficha no hay vista que contar.
        _visitas.Verify(v => v.Incrementar(It.IsAny<long>()), Times.Never);
    }

    [Test]
    public async Task Detalle_FunkoDadoDeBaja_DevuelveNotFound()
    {
        // Arrange: la baja lógica lo saca del catálogo y no tiene ficha.
        var funkoBaja = new FunkoDto(5, "Retirado", Categoria.Dc, 2024, 9.99m, "/images/x.svg", false, false);
        _servicio.Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(funkoBaja);

        // Act
        var resultado = await _controlador.Detalle(5);

        // Assert
        resultado.Should().BeOfType<NotFoundResult>();
    }

    [Test]
    public async Task Alta_FormularioValido_VaciaLaEtiquetaDeLaCacheDeSalida()
    {
        // Arrange
        _servicio.Setup(s => s.CreateAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado(9));

        // Act
        var resultado = await _controlador.Alta(FormularioValido());

        // Assert
        resultado.Should().BeOfType<RedirectToActionResult>();

        // Verify: el alta vacía la etiqueta de la caché de salida exactamente una vez,
        // para que el listado refleje el funko nuevo sin esperar a la caducidad (tarea 13).
        _cacheSalida.Verify(
            c => c.EvictByTagAsync(OutputCacheConfig.Etiqueta, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Alta_NombreDuplicado_NoTocaLaCacheDeSalida()
    {
        // Arrange: el alta rechazada no cambia datos, así que la caché sigue siendo cierta.
        _servicio.Setup(s => s.CreateAsync(It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((FunkoDto?)null);

        // Act
        await _controlador.Alta(FormularioValido());

        // Assert + Verify: el formulario vuelve con el aviso y la caché no se vacía.
        _cacheSalida.Verify(
            c => c.EvictByTagAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Editar_FormularioValido_VaciaLaEtiquetaDeLaCacheDeSalida()
    {
        // Arrange
        _servicio.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());
        _servicio.Setup(s => s.UpdateAsync(1, It.IsAny<Funko>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(FunkoGuardado());

        // Act
        await _controlador.Editar(1, FormularioValido(id: 1));

        // Verify: la edición reflejada al instante vacía la etiqueta una sola vez.
        _cacheSalida.Verify(
            c => c.EvictByTagAsync(OutputCacheConfig.Etiqueta, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Editar_ConIdDeFormularioDistinto_NoTocaLaCacheDeSalida()
    {
        // Act
        await _controlador.Editar(1, FormularioValido(id: 2));

        // Verify: el intento con el Id manipulado no llega a escribir nada (tarea 13).
        _cacheSalida.Verify(
            c => c.EvictByTagAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task Baja_FunkoExistente_VaciaLaEtiquetaDeLaCacheDeSalida()
    {
        // Arrange
        _servicio.Setup(s => s.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        // Act
        await _controlador.Baja(1);

        // Verify: la fila que desaparece deja de estar en la caché de salida al instante.
        _cacheSalida.Verify(
            c => c.EvictByTagAsync(OutputCacheConfig.Etiqueta, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task Baja_FunkoNoExistente_NoTocaLaCacheDeSalida()
    {
        // Arrange: si la baja no tiene efecto, el listado guardado sigue siendo cierto.
        _servicio.Setup(s => s.DeleteAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        // Act
        await _controlador.Baja(99);

        // Verify
        _cacheSalida.Verify(
            c => c.EvictByTagAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
