using FluentAssertions;
using FunkoApp.Shared.Infrastructures;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Config;

/// <summary>
/// Tests del concern de la caché en memoria (punto 21.4.1): sin el registro en el
/// contenedor no hay almacén donde guardar los cálculos del servicio de precios.
/// </summary>
[TestFixture]
[Category("Unit")]
public class CacheConfigTests
{
    [Test]
    public void AddCaching_RegistraLaCacheEnMemoriaEnElContenedor()
    {
        // Arrange
        var servicios = new ServiceCollection();

        // Act
        servicios.AddCaching();
        using var proveedor = servicios.BuildServiceProvider();
        var cache = proveedor.GetService<IMemoryCache>();

        // Assert: sin almacén no hay dónde guardar los valores calculados.
        cache.Should().NotBeNull();
    }
}
