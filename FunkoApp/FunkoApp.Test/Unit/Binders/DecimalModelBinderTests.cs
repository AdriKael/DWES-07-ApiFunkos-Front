using FluentAssertions;
using FunkoApp.Shared.Binders;
using FunkoApp.Test.Fixtures;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Moq;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Binders;

/// <summary>
/// Tests unitarios del binder de decimales (<see cref="DecimalModelBinder"/>).
/// El valor llega por un <see cref="ProveedorDeValoresFake"/> (el "IValueProvider de
/// prueba" del ejemplo) y el contexto de enlazado es un mock de ModelBindingContext,
/// el único doble que necesita el caso. Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class DecimalModelBinderTests
{
    private const string Campo = "PrecioReferencia";

    private Mock<ModelBindingContext> _contexto = null!;
    private ModelStateDictionary _modelo = null!;
    private ModelBindingResult _resultado;
    private DecimalModelBinder _binder = null!;

    [SetUp]
    public void SetUp()
    {
        _modelo = new ModelStateDictionary();
        _resultado = default;

        _contexto = new Mock<ModelBindingContext>();
        _contexto.SetupGet(c => c.ModelName).Returns(Campo);
        _contexto.SetupGet(c => c.ModelState).Returns(_modelo);
        _contexto
            .SetupSet(c => c.Result = It.IsAny<ModelBindingResult>())
            .Callback<ModelBindingResult>(r => _resultado = r);

        _binder = new DecimalModelBinder();
    }

    [Test]
    public async Task BindModelAsync_PrecioConComa_LoNormalizaAPunto()
    {
        // Arrange
        var proveedor = new ProveedorDeValoresFake(new Dictionary<string, string> { [Campo] = "12,75" });
        _contexto.SetupGet(c => c.ValueProvider).Returns(proveedor);

        // Act
        await _binder.BindModelAsync(_contexto.Object);

        // Assert
        _resultado.IsModelSet.Should().BeTrue();
        _resultado.Model.Should().Be(12.75m);
        _modelo[Campo]!.Errors.Should().BeEmpty("un precio con coma no es un error de formato");

        // El valor original se guarda en el ModelState para poder repintar el formulario.
        _modelo[Campo]!.RawValue.Should().Be("12,75");
        _contexto.VerifySet(c => c.Result = It.IsAny<ModelBindingResult>(), Times.Once);
    }

    [Test]
    public async Task BindModelAsync_PrecioConPunto_LoAcepta()
    {
        // Arrange
        var proveedor = new ProveedorDeValoresFake(new Dictionary<string, string> { [Campo] = "12.50" });
        _contexto.SetupGet(c => c.ValueProvider).Returns(proveedor);

        // Act
        await _binder.BindModelAsync(_contexto.Object);

        // Assert
        _resultado.Model.Should().Be(12.50m);
        _modelo[Campo]!.Errors.Should().BeEmpty("un precio con punto no es un error de formato");
        _contexto.VerifySet(c => c.Result = It.IsAny<ModelBindingResult>(), Times.Once);
    }

    [Test]
    public async Task BindModelAsync_ValorNoNumerico_AnotaUnErrorEnElModelState()
    {
        // Arrange
        var proveedor = new ProveedorDeValoresFake(new Dictionary<string, string> { [Campo] = "doce euros" });
        _contexto.SetupGet(c => c.ValueProvider).Returns(proveedor);

        // Act
        await _binder.BindModelAsync(_contexto.Object);

        // Assert
        _modelo.IsValid.Should().BeFalse();
        _modelo[Campo]!.Errors.Should().ContainSingle()
            .Which.ErrorMessage.Should().Contain("no es un número válido");

        // Con error no se fija ningún modelo.
        _contexto.VerifySet(c => c.Result = It.IsAny<ModelBindingResult>(), Times.Never);
    }

    [Test]
    public async Task BindModelAsync_ValorVacio_NoFijaElResultado()
    {
        // Arrange
        var proveedor = new ProveedorDeValoresFake(new Dictionary<string, string> { [Campo] = "  " });
        _contexto.SetupGet(c => c.ValueProvider).Returns(proveedor);

        // Act
        await _binder.BindModelAsync(_contexto.Object);

        // Assert
        _resultado.IsModelSet.Should().BeFalse();
        _modelo[Campo]!.Errors.Should().BeEmpty("un campo vacío no es un error de formato");
        _contexto.VerifySet(c => c.Result = It.IsAny<ModelBindingResult>(), Times.Never);
    }

    [Test]
    public async Task BindModelAsync_SinValorParaEseCampo_NoHaceNada()
    {
        // Arrange: el proveedor no conoce ese nombre de campo.
        var proveedor = new ProveedorDeValoresFake(new Dictionary<string, string>());
        _contexto.SetupGet(c => c.ValueProvider).Returns(proveedor);

        // Act
        await _binder.BindModelAsync(_contexto.Object);

        // Assert
        _resultado.IsModelSet.Should().BeFalse();
        _modelo.Should().NotContainKey(Campo);
        _contexto.VerifySet(c => c.Result = It.IsAny<ModelBindingResult>(), Times.Never);
    }
}
