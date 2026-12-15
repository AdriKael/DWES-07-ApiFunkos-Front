using FluentAssertions;
using FunkoApp.Shared.Config;
using FunkoApp.Shared.Infrastructures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Config;

/// <summary>
/// Tests del patrón de opciones (punto 20): la sección Tienda del JSON se convierte en
/// un objeto tipado que se inyecta, y la validación declarada en OptionsConfig corta el
/// arranque si la clave obligatoria viene vacía. Son los dos lados de la misma moneda,
/// igual que el AppConfigTests del ejemplo 07-ProductosConfiguracion, aquí con la
/// sección Tienda que pide la tarea 12 de la práctica. Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class TiendaConfigTests
{
    /// <summary>
    /// Monta un contenedor mínimo con las opciones ligadas a la configuración dada.
    /// </summary>
    /// <param name="pares">Claves y valores de la configuración en memoria.</param>
    /// <returns>Proveedor de servicios con las opciones registradas.</returns>
    private static ServiceProvider Contenedor(IDictionary<string, string?> pares)
    {
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(pares)
            .Build();

        var servicios = new ServiceCollection();
        servicios.AddAppOptions(configuracion);
        return servicios.BuildServiceProvider();
    }

    [TestFixture]
    public class CasosValidos
    {
        [Test]
        public void SeccionTienda_ConLosTresValores_SeConvierteEnTiendaConfig()
        {
            // Arrange
            using var proveedor = Contenedor(new Dictionary<string, string?>
            {
                ["Tienda:Nombre"] = "FunkoVerse DEV",
                ["Tienda:Moneda"] = "EUR",
                ["Tienda:Iva"] = "21"
            });

            // Act
            var opciones = proveedor.GetRequiredService<IOptions<TiendaConfig>>().Value;

            // Assert
            opciones.Nombre.Should().Be("FunkoVerse DEV");
            opciones.Moneda.Should().Be("EUR");
            opciones.Iva.Should().Be(21m);
        }

        [Test]
        public void SeccionTienda_SoloRedefineElNombre_LosDemasValoresConservanElBase()
        {
            // Arrange: como appsettings.Development.json, que solo trae el nombre
            using var proveedor = Contenedor(new Dictionary<string, string?>
            {
                ["Tienda:Nombre"] = "FunkoVerse DEV",
                ["Tienda:Moneda"] = "EUR"
            });

            // Act
            var opciones = proveedor.GetRequiredService<IOptions<TiendaConfig>>().Value;

            // Assert: la superposición es clave a clave, no fichero a fichero
            opciones.Nombre.Should().Be("FunkoVerse DEV");
            opciones.Moneda.Should().Be("EUR");
            opciones.Iva.Should().Be(0m);
        }
    }

    [TestFixture]
    public class CasosInvalidos
    {
        [Test]
        public void SeccionTienda_SinNombre_LanzaOptionsValidationException()
        {
            // Arrange: una sección Tienda olvidada en todos los ficheros
            using var proveedor = Contenedor(new Dictionary<string, string?>());

            // Act
            var accion = () => _ = proveedor.GetRequiredService<IOptions<TiendaConfig>>().Value;

            // Assert
            var excepcion = accion.Should().Throw<OptionsValidationException>().Which;
            excepcion.Failures.Should().Contain(mensaje => mensaje.Contains("Tienda:Nombre"));
        }
    }
}
