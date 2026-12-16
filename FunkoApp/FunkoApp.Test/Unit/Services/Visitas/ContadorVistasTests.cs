using FluentAssertions;
using FunkoApp.Shared.Services.Visitas;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Services.Visitas;

/// <summary>
/// Tests unitarios del contador de vistas (<see cref="ContadorVistas"/>).
/// Es una clase pura (un diccionario compartido): se prueba con el objeto real,
/// sin dobles de prueba. Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class ContadorVistasTests
{
    private ContadorVistas _contador = null!;

    [SetUp]
    public void SetUp()
    {
        _contador = new ContadorVistas();
    }

    [Test]
    public void Incrementar_PrimeraVista_DevuelveUno()
    {
        // Act
        var vistas = _contador.Incrementar(1);

        // Assert
        vistas.Should().Be(1);
    }

    [Test]
    public void Incrementar_VistasSeguidas_LasSumaTodas()
    {
        // Act
        _contador.Incrementar(1);
        _contador.Incrementar(1);
        var vistas = _contador.Incrementar(1);

        // Assert
        vistas.Should().Be(3, "tres visitas seguidas ven 1, 2, 3");
    }

    [Test]
    public void Incrementar_FunkosDistintos_LlevaCadaUnoSuCuenta()
    {
        // Arrange
        _contador.Incrementar(1);
        _contador.Incrementar(1);

        // Act
        var vistasDelOtro = _contador.Incrementar(2);

        // Assert
        vistasDelOtro.Should().Be(1);
        _contador.De(1).Should().Be(2, "cada funko lleva su propio contador");
    }

    [Test]
    public void De_FunkoSinVistas_DevuelveCero()
    {
        // Act
        var vistas = _contador.De(999);

        // Assert
        vistas.Should().Be(0);
    }

    [Test]
    public void De_FunkoVisto_DevuelveElTotalSinSumar()
    {
        // Arrange
        _contador.Incrementar(7);

        // Act
        var vistas = _contador.De(7);

        // Assert
        vistas.Should().Be(1, "consultar no suma vistas");
        _contador.De(7).Should().Be(1);
    }
}
