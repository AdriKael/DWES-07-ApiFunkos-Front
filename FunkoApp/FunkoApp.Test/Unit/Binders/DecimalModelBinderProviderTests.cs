using FluentAssertions;
using FunkoApp.Shared.Binders;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;
using Moq;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Binders;

/// <summary>
/// Tests unitarios del proveedor del binder de decimales
/// (<see cref="DecimalModelBinderProvider"/>). El contexto del proveedor es un mock
/// (el "ModelBinderProviderContext simulado" del ejemplo) con la metadata real que
/// prepara EmptyModelMetadataProvider. Patrón AAA y Verify sobre el mock.
/// </summary>
[TestFixture]
[Category("Unit")]
public class DecimalModelBinderProviderTests
{
    private readonly EmptyModelMetadataProvider _metadata = new();
    private DecimalModelBinderProvider _proveedor = null!;

    [SetUp]
    public void SetUp()
    {
        _proveedor = new DecimalModelBinderProvider();
    }

    [Test]
    public void GetBinder_MetadataDeDecimal_DevuelveElBinderDeDecimales()
    {
        // Arrange
        var contexto = new Mock<ModelBinderProviderContext>();
        contexto.SetupGet(c => c.Metadata).Returns(_metadata.GetMetadataForType(typeof(decimal)));

        // Act
        var binder = _proveedor.GetBinder(contexto.Object);

        // Assert
        binder.Should().BeOfType<DecimalModelBinder>();
        contexto.VerifyGet(c => c.Metadata, Times.AtLeastOnce);
    }

    [Test]
    public void GetBinder_MetadataDeDecimalNullable_DevuelveElBinderDeDecimales()
    {
        // Arrange
        var contexto = new Mock<ModelBinderProviderContext>();
        contexto.SetupGet(c => c.Metadata).Returns(_metadata.GetMetadataForType(typeof(decimal?)));

        // Act
        var binder = _proveedor.GetBinder(contexto.Object);

        // Assert
        binder.Should().BeOfType<DecimalModelBinder>();
        contexto.VerifyGet(c => c.Metadata, Times.AtLeastOnce);
    }

    [Test]
    public void GetBinder_MetadataDeEntero_DevuelveNull()
    {
        // Arrange
        var contexto = new Mock<ModelBinderProviderContext>();
        contexto.SetupGet(c => c.Metadata).Returns(_metadata.GetMetadataForType(typeof(int)));

        // Act
        var binder = _proveedor.GetBinder(contexto.Object);

        // Assert
        binder.Should().BeNull("el binder propio solo se aplica a decimales");
        contexto.VerifyGet(c => c.Metadata, Times.AtLeastOnce);
    }
}
