using System.Net;
using FluentAssertions;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Tests de integración de la visión Razor Pages: la app entera arrancada con la fábrica
/// de 28.10, con su base InMemory propia y la semilla de ejemplo. Cada caso recorre la
/// petición HTTP desde la interfaz hasta la persistencia. Patrón AAA en todos ellos.
/// </summary>
[TestFixture]
[Category("Integration")]
public class RazorPagesTests
{
    private FunkoAppWebApplicationFactory<FunkoApp.RazorPages.Pages.IndexModel> _fabrica = null!;
    private HttpClient _cliente = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _fabrica = new FunkoAppWebApplicationFactory<FunkoApp.RazorPages.Pages.IndexModel>();
        _cliente = AyudanteHttp.CrearCliente(_fabrica);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _cliente.Dispose();
        _fabrica.Dispose();
    }

    [Test]
    public async Task ApiCatalogo_PublicaCabecerasDeCache()
    {
        // Act: endpoint JSON sin sesión, identidad ni datos personalizados.
        var respuesta = await _cliente.GetAsync("/api/catalogo");

        // Assert: Response Caching publica una política de 60 segundos.
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        respuesta.Headers.CacheControl.Should().NotBeNull();
        respuesta.Headers.CacheControl!.Public.Should().BeTrue();
        respuesta.Headers.CacheControl.MaxAge.Should().Be(TimeSpan.FromSeconds(60));
        (await respuesta.Content.ReadAsStringAsync()).Should().Contain("Batman");
    }

    [Test]
    public async Task Portada_PintaLaConfiguracionDeLaTienda()
    {
        // Arrange: la fábrica arranca en Development, cuyo appsettings redefine el nombre.

        // Act
        var respuesta = await _cliente.GetAsync("/");

        // Assert: la sección Tienda del entorno activo manda, sin tocar una línea de código.
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        (await respuesta.Content.ReadAsStringAsync()).Should().Contain("FunkoVerse DEV");
    }

    [Test]
    public async Task Portada_ConIdiomaNoSoportado_CaeEnLaCulturaNeutra()
    {
        // Arrange: el francés no está entre las culturas admitidas (tarea 14).

        // Act
        var respuesta = await _cliente.GetAsync("/?lang=fr-FR");

        // Assert: la petición no rompe y el servidor responde con la cultura neutra.
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        respuesta.Content.Headers.ContentLanguage.Should().Contain("es-ES");
    }

    [Test]
    public async Task ApiCatalogo_AceptaCompresionGzip()
    {
        // Arrange
        using var peticion = new HttpRequestMessage(HttpMethod.Get, "/api/catalogo");
        peticion.Headers.AcceptEncoding.ParseAdd("gzip");

        // Act
        using var respuesta = await _cliente.SendAsync(peticion);

        // Assert: el middleware negocia GZIP para el JSON público.
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        respuesta.Content.Headers.ContentEncoding.Should().Contain("gzip");
    }

    [TestCase("en-US", "YOUR COLLECTIBLE UNIVERSE")]
    [TestCase("ja-JP", "あなたのコレクターズユニバース")]
    public async Task Portada_RespetaElIdiomaSolicitado(string idioma, string textoEsperado)
    {
        using var cliente = AyudanteHttp.CrearCliente(_fabrica);
        var respuesta = await cliente.GetAsync("/?lang=" + idioma);
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        respuesta.Content.Headers.ContentLanguage.Should().Contain(idioma);
        (await respuesta.Content.ReadAsStringAsync()).Should().Contain(textoEsperado);
    }

    [Test]
    public async Task SelectorIdioma_GuardaCookieYRedirige()
    {
        using var cliente = AyudanteHttp.CrearCliente(_fabrica);
        var respuesta = await cliente.GetAsync("/Idioma?lang=ja-JP");
        respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        respuesta.Headers.GetValues("Set-Cookie").Should().Contain(c => c.StartsWith(".AspNetCore.Culture="));

        // El mismo cliente conserva la cookie y recibe la portada en el idioma elegido.
        var portada = await cliente.GetAsync("/");
        portada.StatusCode.Should().Be(HttpStatusCode.OK);
        (await portada.Content.ReadAsStringAsync()).Should().Contain("あなたのコレクターズユニバース");
    }

    [TestCase("en-US", "SIGN IN")]
    [TestCase("ja-JP", "ログイン")]
    public async Task Login_RespetaElIdiomaSolicitado(string idioma, string textoEsperado)
    {
        using var cliente = AyudanteHttp.CrearCliente(_fabrica);
        var respuesta = await cliente.GetAsync("/Account/Login?lang=" + idioma);
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        (await respuesta.Content.ReadAsStringAsync()).Should().Contain(textoEsperado);
    }

    [Test]
    public async Task Portada_Devuelve200ConLasTarjetasDelCatalogo()
    {
        // Act
        var respuesta = await _cliente.GetAsync("/");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await respuesta.Content.ReadAsStringAsync();
        html.Should().Contain("Añadir al carrito", "las tarjetas de la portada llevan su botón");
    }

    [Test]
    public async Task Catalogo_Devuelve200ConElBotonDeCarrito()
    {
        // Act
        var respuesta = await _cliente.GetAsync("/Catalogo");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await respuesta.Content.ReadAsStringAsync();
        html.Should().Contain("Añadir al carrito");
    }

    [Test]
    public async Task Ficha_FunkoExistente_Devuelve200()
    {
        // Act
        var respuesta = await _cliente.GetAsync("/funkos/1");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task Ficha_FunkoInexistente_Devuelve404()
    {
        // Act
        var respuesta = await _cliente.GetAsync("/funkos/9999");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task Gestion_SinIdentidad_RedirigeAlAcceso()
    {
        // Arrange: un cliente nuevo, sin las cookies del admin de los otros tests.

        // Act
        using var anonimo = AyudanteHttp.CrearCliente(_fabrica);
        var respuesta = await anonimo.GetAsync("/Admin/Funkos");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        respuesta.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Test]
    public async Task Carrito_AnadirSinIdentidad_RedirigeAlAcceso()
    {
        // Arrange: un cliente nuevo, sin identidad, y el token de una tarjeta.
        using var anonimo = AyudanteHttp.CrearCliente(_fabrica);
        var catalogo = await anonimo.GetAsync("/Catalogo");
        var token = AyudanteHttp.ExtraerToken(await catalogo.Content.ReadAsStringAsync());

        // Act
        var respuesta = await anonimo.PostAsync("/Carrito?handler=Anadir", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["id"] = "3"
            }));

        // Assert: comprar es de quien se ha identificado; el botón lo ve todo el
        // mundo, pero sin identidad la petición aterriza en el acceso.
        respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        respuesta.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Test]
    public async Task Carrito_AnadirALaCesta_ApareceLaLinea()
    {
        // Arrange: comprar exige identidad, así que primero se entra con el admin.
        await AyudanteHttp.IniciarSesionAdminAsync(_cliente);
        var catalogo = await _cliente.GetAsync("/Catalogo");
        var token = AyudanteHttp.ExtraerToken(await catalogo.Content.ReadAsStringAsync());

        // Act
        var respuesta = await _cliente.PostAsync("/Carrito?handler=Anadir", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["id"] = "3"
            }));

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect, "el POST cierra con PRG");

        var cesta = await _cliente.GetAsync("/Carrito");
        var html = await cesta.Content.ReadAsStringAsync();
        html.Should().Contain("value=\"3\"", "la cesta muestra la línea del funko añadido");
    }

    [Test]
    public async Task CicloCrud_ConRolAdmin_CreaEditaYDaDeBajaUnFunko()
    {
        // Arrange: acceso del admin y nombre único, para no tocarse con otros tests.
        await AyudanteHttp.IniciarSesionAdminAsync(_cliente);
        var nombre = $"Funko Test {Guid.NewGuid():N}"[..24];
        var nombreEditado = $"{nombre} Editado";

        var panel = await _cliente.GetAsync("/Admin/Funkos");
        var token = AyudanteHttp.ExtraerToken(await panel.Content.ReadAsStringAsync());

        // Act: alta
        var alta = await _cliente.PostAsync("/Admin/Funkos?handler=Save", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Alta.Id"] = "0",
                ["Alta.Nombre"] = nombre,
                ["Alta.Categoria"] = "Marvel",
                ["Alta.Anio"] = "2024",
                ["Alta.PrecioReferencia"] = "19.99",
                ["Alta.EsNovedad"] = "true",
                ["Alta.Etiquetas"] = "oferta"
            }));

        // Assert: el alta cierra con PRG y el funko aparece en el panel
        alta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var htmlAlta = await _cliente.GetStringAsync("/Admin/Funkos");
        htmlAlta.Should().Contain(nombre);

        // El identificador del nuevo funko es el que pinta su fila (#009, #010...)
        var id = int.Parse(System.Text.RegularExpressions.Regex
            .Match(htmlAlta[htmlAlta.IndexOf(nombre, StringComparison.Ordinal)..], "#(\\d{3})")
            .Groups[1].Value);

        // Act: edición
        var editar = await _cliente.PostAsync("/Admin/Funkos?handler=Save", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Alta.Id"] = id.ToString(),
                ["Alta.Nombre"] = nombreEditado,
                ["Alta.Categoria"] = "Cine",
                ["Alta.Anio"] = "2025",
                ["Alta.PrecioReferencia"] = "21.50",
                ["Alta.EsNovedad"] = "false",
                ["Alta.Etiquetas"] = "oferta",
                ["Alta.Imagen"] = "/images/funko-sin-imagen.svg"
            }));

        // Assert: la edición cierra con PRG y el nombre cambia en el panel
        editar.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var htmlEdit = await _cliente.GetStringAsync("/Admin/Funkos");
        htmlEdit.Should().Contain(nombreEditado);

        // Act: baja lógica
        var baja = await _cliente.PostAsync("/Admin/Funkos?handler=Delete", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["DeleteId"] = id.ToString()
            }));

        // Assert: la baja cierra con PRG y el funko desaparece del catálogo público
        baja.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var catalogo = await _cliente.GetStringAsync("/Catalogo");
        catalogo.Should().NotContain(nombreEditado, "la baja lógica lo saca del catálogo");
    }
}
