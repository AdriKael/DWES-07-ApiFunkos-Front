using FluentAssertions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E.Mvc;

/// <summary>
/// Pruebas de extremo a extremo de la visión MVC (punto 24, tarea 15): la misma batería
/// que en Razor Pages, pero contra la aplicación de controladores corriendo en su puerto
/// (5045). Las dos suites son simétricas a propósito: lo único que cambia es la URL base
/// y los identificadores de los campos del formulario de alta.
/// </summary>
[TestFixture]
public class MvcPlaywrightTests : PageTest
{
    private const string Url = "http://localhost:5045";

    [Test]
    public async Task Portada_Carga_MuestraElCatalogoEnEspanol()
    {
        // Act
        await Page.GotoAsync($"{Url}/?lang=es-ES");

        // Assert
        await Expect(Page.Locator("h2")).ToContainTextAsync("catálogo");
    }

    [Test]
    public async Task Alta_FlujoCompleto_CreaElFunkoYSeVeEnElListado()
    {
        // Arrange: la gestión es solo para el Admin, así que primero se accede con su cuenta.
        await Page.GotoAsync($"{Url}/Account/Login?lang=es-ES");
        await Page.Locator("input[type='email']").FillAsync("admin@funkoverse.es");
        await Page.Locator("input[type='password']").FillAsync("Clave1234!");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Entrar" }).ClickAsync();

        await Page.GotoAsync($"{Url}/Funkos/Alta");
        var nombre = $"Funko E2E {Guid.NewGuid():N}";

        await Page.Locator("#Nombre").FillAsync(nombre);
        await Page.Locator("#Anio").FillAsync("2026");
        await Page.Locator("#PrecioReferencia").FillAsync("3.50");

        // Act: el alta cierra con Post-Redirect-Get: el navegador aterriza en el listado,
        // que refleja el funko nuevo al instante porque el alta vació la caché de salida.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Crear Funko" }).ClickAsync();
        await Page.WaitForURLAsync("**/Funkos");

        // Assert: el funko nuevo aparece en el listado; su nombre se escribe único para
        // que la prueba se pueda repetir (F.I.R.S.T.: repetibles).
        await Expect(Page.GetByText(nombre)).ToBeVisibleAsync();
    }

    [Test]
    public async Task RutaInexistente_Devuelve404()
    {
        // Act
        var respuesta = await Page.GotoAsync($"{Url}/ruta-que-no-existe");

        // Assert
        respuesta.Should().NotBeNull();
        respuesta!.Status.Should().Be(404);
    }
}
