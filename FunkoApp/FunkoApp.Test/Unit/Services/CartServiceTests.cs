using FluentAssertions;
using FunkoApp.Shared.Dtos;
<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;
=======
>>>>>>> dev
using FunkoApp.Shared.Services.Cart;
using FunkoApp.Test.Fixtures;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Services;

/// <summary>
/// Tests unitarios del servicio de la cesta (<see cref="CartService"/>).
/// La cesta vive en la sesión y se separa por identidad, así que el doble de prueba es una
/// <see cref="SesionFake"/> enganchada a un HttpContext de mentira: sin servidor,
/// sin cookies y sin tocar la sesión de verdad. Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class CartServiceTests
{
    private SesionFake _sesion = null!;
    private CartService _servicio = null!;

    [SetUp]
    public void SetUp()
    {
        _sesion = new SesionFake();
        var accessor = new AccessorFake { HttpContext = ContextoConSesion.Crear(_sesion) };
        _servicio = new CartService(accessor, NullLogger<CartService>.Instance);
    }

    [Test]
    public void Anadir_FunkoNuevo_CreaLaLineaConUnaUnidad()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false);
=======
        var funko = new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false);
>>>>>>> dev

        // Act
        _servicio.Anadir(funko);

        // Assert
        var linea = _servicio.Lineas.Should().ContainSingle().Subject;
        linea.FunkoId.Should().Be(1);
        linea.Nombre.Should().Be("Batman");
        linea.PrecioUnitario.Should().Be(24.19m);
        linea.Cantidad.Should().Be(1);
    }

    [Test]
    public void Anadir_FunkoRepetido_SubeLaCantidadDeLaMismaLinea()
    {
        // Arrange
<<<<<<< HEAD
        var funko = new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false);
=======
        var funko = new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false);
>>>>>>> dev
        _servicio.Anadir(funko);

        // Act
        _servicio.Anadir(funko);

        // Assert
        var linea = _servicio.Lineas.Should().ContainSingle("el mismo funko no repite línea").Subject;
        linea.Cantidad.Should().Be(2);
    }

    [Test]
    public void Quitar_FunkoQueEstaEnLaCesta_LaQuitaYDevuelveTrue()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false));
        _servicio.Anadir(new FunkoDto(2, "Joker", Categoria.Dc, 2024, 17.99m, "/images/joker.svg", true, false));
=======
        _servicio.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false));
        _servicio.Anadir(new FunkoDto(2, "Joker", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 17.99m, "/images/joker.svg", true, false));
>>>>>>> dev

        // Act
        var resultado = _servicio.Quitar(1);

        // Assert
        resultado.Should().BeTrue();
        _servicio.Lineas.Should().ContainSingle().Which.FunkoId.Should().Be(2);
    }

    [Test]
    public void Quitar_FunkoQueNoEstaEnLaCesta_DevuelveFalse()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false));
=======
        _servicio.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false));
>>>>>>> dev

        // Act
        var resultado = _servicio.Quitar(999);

        // Assert
        resultado.Should().BeFalse();
        _servicio.Lineas.Should().ContainSingle("nadie ha tocado la línea que había");
    }

    [Test]
    public void Vaciar_DejaLaCestaSinLineas()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false));
=======
        _servicio.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false));
>>>>>>> dev

        // Act
        _servicio.Vaciar();

        // Assert
        _servicio.Lineas.Should().BeEmpty();
    }

    [Test]
    public void Resumen_SumaCantidadesEImportesDeTodasLasLineas()
    {
        // Arrange
<<<<<<< HEAD
        _servicio.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 10m, "/images/batman.svg", true, false));
        _servicio.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 10m, "/images/batman.svg", true, false));
        _servicio.Anadir(new FunkoDto(2, "Joker", Categoria.Dc, 2024, 5m, "/images/joker.svg", true, false));
=======
        _servicio.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 10m, "/images/batman.svg", true, false));
        _servicio.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 10m, "/images/batman.svg", true, false));
        _servicio.Anadir(new FunkoDto(2, "Joker", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 5m, "/images/joker.svg", true, false));
>>>>>>> dev

        // Act
        var resumen = _servicio.Resumen();

        // Assert
        resumen.Unidades.Should().Be(3);
        resumen.Total.Should().Be(30.25m);
    }

    [Test]
    public void Carrito_DosUsuariosEnLaMismaSesion_MantieneCestasSeparadas()
    {
        var contexto = ContextoConSesion.Crear(_sesion);
        contexto.User = new System.Security.Claims.ClaimsPrincipal(
            new System.Security.Claims.ClaimsIdentity(
                [new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "usuario-1")], "test"));
        var accessor = new AccessorFake { HttpContext = contexto };
        var servicioUsuario1 = new CartService(accessor, NullLogger<CartService>.Instance);
<<<<<<< HEAD
        servicioUsuario1.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 10m, "/images/batman.svg", true, false));
=======
        servicioUsuario1.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 10m, "/images/batman.svg", true, false));
>>>>>>> dev

        contexto.User = new System.Security.Claims.ClaimsPrincipal(
            new System.Security.Claims.ClaimsIdentity(
                [new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "usuario-2")], "test"));
        var servicioUsuario2 = new CartService(accessor, NullLogger<CartService>.Instance);

        servicioUsuario2.Lineas.Should().BeEmpty();
<<<<<<< HEAD
        servicioUsuario2.Anadir(new FunkoDto(2, "Joker", Categoria.Dc, 2024, 5m, "/images/joker.svg", true, false));
=======
        servicioUsuario2.Anadir(new FunkoDto(2, "Joker", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 5m, "/images/joker.svg", true, false));
>>>>>>> dev

        contexto.User = new System.Security.Claims.ClaimsPrincipal(
            new System.Security.Claims.ClaimsIdentity(
                [new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "usuario-1")], "test"));
        servicioUsuario1.Lineas.Should().ContainSingle().Which.FunkoId.Should().Be(1);
    }

    [Test]
    public void Anadir_SinPeticionDetras_LanzaInvalidOperationException()
    {
        // Arrange: un accessor sin HttpContext, como si alguien usara el servicio
        // fuera de una petición.
        var servicio = new CartService(new AccessorFake(), NullLogger<CartService>.Instance);

        // Act
<<<<<<< HEAD
        Action accion = () => servicio.Anadir(new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, false));
=======
        Action accion = () => servicio.Anadir(new FunkoDto(1, "Batman", 1, "DC", "64b000000000000000000001", "Grupo Cladellas", 2024, 19.99m, "/images/batman.svg", true, false));
>>>>>>> dev

        // Assert
        accion.Should().Throw<InvalidOperationException>()
            .WithMessage("*sesión*");
    }
}
