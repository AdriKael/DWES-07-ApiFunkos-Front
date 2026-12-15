using FluentAssertions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace FunkoApp.Test.E2E.Pages;

/// <summary>
/// Pruebas de extremo a extremo de la visión Razor Pages (punto 24, tarea 15): abren
/// Chromium contra la aplicación corriendo en su puerto (5044) y comprueban la portada,
/// el flujo de alta del catálogo y la respuesta 404. Cada prueba trabaja con su propio
/// contexto de navegador, sin cookies de las otras. La query ?lang fija la cultura de la
/// petición, así que la prueba sale igual en cualquier equipo, sea cual sea su idioma.
/// </summary>
[TestFixture]
public class PagesPlaywrightTests : PageTest
{
    private const string Url = "http://localhost:5044";

    [Test]
    public async Task Portada_Carga_MuestraElSaludoEnEspanol()
    {
        // Act
        await Page.GotoAsync($"{Url}/?lang=es-ES");

        // Assert
        await Expect(Page.Locator("h1")).ToContainTextAsync("Encuentra tu próximo");
    }

    [Test]
    public async Task Alta_FlujoCompleto_CreaElFunkoYSeVeEnElPanel()
    {
        // Arrange: la gestión es solo para el Admin, así que primero se accede con su cuenta.
        await Page.GotoAsync($"{Url}/Account/Login?lang=es-ES");
        await Page.Locator("input[type='email']").FillAsync("admin@funkoverse.es");
        await Page.Locator("input[type='password']").FillAsync("Clave1234!");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Entrar" }).ClickAsync();

        await Page.GotoAsync($"{Url}/Admin/Funkos");
        var nombre = $"Funko E2E {Guid.NewGuid():N}";

        await Page.Locator("#Alta_Nombre").FillAsync(nombre);
        await Page.Locator("#Alta_Anio").FillAsync("2026");
        await Page.Locator("#Alta_PrecioReferencia").FillAsync("3.50");

        // Act: el alta cierra con Post-Redirect-Get: el navegador aterriza en el panel.
        await Page.GetByRole(AriaRole.Button, new() { Name = "Crear Funko" }).ClickAsync();
        await Page.WaitForURLAsync("**/Admin/Funkos");

        // Assert: el funko nuevo aparece en el panel; su nombre se escribe único para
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
