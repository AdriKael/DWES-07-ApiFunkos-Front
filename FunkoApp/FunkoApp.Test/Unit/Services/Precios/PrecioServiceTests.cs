using FluentAssertions;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Infrastructures;
using FunkoApp.Shared.Models.Enums;
using FunkoApp.Shared.Services.Precios;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Services.Precios;

/// <summary>
/// Tests del servicio de precios con caché en memoria (punto 21.2.1).
/// Se usa un MemoryCache REAL (no un simulacro): lo que se comprueba es justo lo que
/// enseña el punto 21.2.1, que dos peticiones hacen un solo cálculo y que, pasada la
/// caducidad, el cálculo vuelve a ejecutarse. Mismo esquema que el StatsServiceTests del
/// ejemplo 08-ProductosOptimizacion, aquí sobre el precio de la ficha. Patrón AAA.
/// </summary>
[TestFixture]
[Category("Unit")]
public class PrecioServiceTests
{
    private PrecioService _servicio = null!;
    private FunkoDto _funko = null!;

    [SetUp]
    public void SetUp()
    {
        // El almacén es el mismo tipo que registra CacheConfig en la aplicación.
        var cache = new MemoryCache(new MemoryCacheOptions());
        _servicio = new PrecioService(cache);
        _funko = new FunkoDto(1, "Batman", Categoria.Dc, 2024, 19.99m, "/images/batman.svg", true, true);
    }

    [Test]
    public async Task PrecioConIvaAsync_PrimeraPeticion_CuentaUnaPeticionYUnCalculo()
    {
        // Act
        var precio = await _servicio.PrecioConIvaAsync(_funko);

        // Assert
        precio.Should().Be(_funko.PrecioFinal);
        _servicio.Linea.Should().Be("peticion 1 | calculos: 1");
    }

    [Test]
    public async Task PrecioConIvaAsync_SegundaPeticion_SubeElContadorPeroNoRepiteElCalculo()
    {
        // Arrange: la primera llamada llena la caché con su cálculo.
        var primera = await _servicio.PrecioConIvaAsync(_funko);

        // Act
        var segunda = await _servicio.PrecioConIvaAsync(_funko);

        // Assert: el número de peticiones sube y el de cálculos se queda; las dos
        // peticiones se ven como un solo cálculo.
        primera.Should().Be(_funko.PrecioFinal);
        segunda.Should().Be(_funko.PrecioFinal);
        _servicio.Linea.Should().Be("peticion 2 | calculos: 1");
    }

    [Test]
    public async Task PrecioConIvaAsync_OtroFunko_TieneSuPropiaClaveYCalculaElSuyo()
    {
        // Arrange: cada funko guarda su precio con su propia clave.
        await _servicio.PrecioConIvaAsync(_funko);
        var otro = new FunkoDto(2, "Naruto", Categoria.Anime, 2023, 29.99m, "/images/naruto.svg", true, false);

        // Act
        await _servicio.PrecioConIvaAsync(otro);

        // Assert
        _servicio.Linea.Should().Be("peticion 2 | calculos: 2");
    }

    [Test]
    public async Task PrecioConIvaAsync_TrasCaducar_VuelveACalcular()
    {
        // Arrange
        await _servicio.PrecioConIvaAsync(_funko);

        // Act: se espera a que pase la caducidad de 10 segundos de la entrada.
        await Task.Delay(TimeSpan.FromSeconds(10.5));
        await _servicio.PrecioConIvaAsync(_funko);

        // Assert: la caché caducó, así que el cálculo se repite.
        _servicio.Linea.Should().Be("peticion 2 | calculos: 2");
    }

    [Test]
    public void ServicesConfig_RegistraPreciosComoSingleton()
    {
        // Arrange: los contadores solo tienen sentido si sobreviven a la petición que los
        // incrementa; con un servicio por petición siempre dirían "1".
        var servicios = new ServiceCollection();
        servicios.AddCaching();
        servicios.AddServices();

        using var proveedor = servicios.BuildServiceProvider();
        using var ambito1 = proveedor.CreateScope();
        using var ambito2 = proveedor.CreateScope();

        // Act
        var uno = ambito1.ServiceProvider.GetRequiredService<IPrecioService>();
        var dos = ambito2.ServiceProvider.GetRequiredService<IPrecioService>();

        // Assert: dos ámbitos distintos, la misma instancia.
        uno.Should().BeSameAs(dos);
    }
}
