using System.Net;
using System.Text.Json;
using FluentAssertions;
using NUnit.Framework;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Tests de integración de la visión MVC: la app entera arrancada con la fábrica de
/// 28.10, con su base InMemory propia y la semilla de ejemplo. Recorren la petición
/// HTTP desde la interfaz hasta la persistencia. Patrón AAA en todos ellos.
/// </summary>
[TestFixture]
[Category("Integration")]
public class MvcTests
{
    private FunkoAppWebApplicationFactory<FunkoApp.Mvc.Controllers.FunkosController> _fabrica = null!;
    private HttpClient _cliente = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _fabrica = new FunkoAppWebApplicationFactory<FunkoApp.Mvc.Controllers.FunkosController>();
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

    [TestCase("en-US", "catalog")]
    [TestCase("ja-JP", "カタログ")]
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
        var respuesta = await cliente.GetAsync("/Idioma?lang=en-US");
        respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        respuesta.Headers.GetValues("Set-Cookie").Should().Contain(c => c.StartsWith(".AspNetCore.Culture="));

        // El mismo cliente conserva la cookie y recibe la portada en el idioma elegido.
        var portada = await cliente.GetAsync("/");
        portada.StatusCode.Should().Be(HttpStatusCode.OK);
        (await portada.Content.ReadAsStringAsync()).Should().Contain("catalog");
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
    public async Task Catalogo_Devuelve200ConElBotonDeCarrito()
    {
        // Act
        var respuesta = await _cliente.GetAsync("/Funkos");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await respuesta.Content.ReadAsStringAsync();
        html.Should().Contain("Añadir al carrito", "las tarjetas del catálogo llevan su botón");
    }

    [Test]
    public async Task Detalle_FunkoExistente_Devuelve200()
    {
        // Act
        var respuesta = await _cliente.GetAsync("/funkos/1");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task Detalle_FunkoInexistente_Devuelve404()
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
        var respuesta = await anonimo.GetAsync("/Funkos/Alta");

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        respuesta.Headers.Location!.ToString().Should().Contain("/Account/Login");
    }

    [Test]
    public async Task Editar_ConIdManipulado_NoTocaElRegistro()
    {
        // Arrange: acceso del admin y el token del formulario de edición del funko 1...
        await AyudanteHttp.IniciarSesionAdminAsync(_cliente);
        var edicion = await _cliente.GetAsync("/Funkos/Editar/1");
        var token = AyudanteHttp.ExtraerToken(await edicion.Content.ReadAsStringAsync());

        // ...pero el campo oculto Id lo cambia a mano alguien con F12 y dice 2.
        var nombreTruco = $"Truco {Guid.NewGuid():N}"[..16];

        // Act
        var respuesta = await _cliente.PostAsync("/Funkos/Editar/1", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Id"] = "2",
                ["Nombre"] = nombreTruco,
                ["Categoria"] = "Marvel",
                ["Anio"] = "2024",
                ["PrecioReferencia"] = "19.99"
            }));

        // Assert
        respuesta.StatusCode.Should().Be(HttpStatusCode.OK, "el formulario vuelve con el aviso");
        var html = await respuesta.Content.ReadAsStringAsync();
        html.Should().Contain("no coincide con el de la ruta");

        // El registro que enlazó el catálogo es el único que puede tocarse: el 2 sigue igual.
        var ficha2 = await _cliente.GetStringAsync("/funkos/2");
        ficha2.Should().NotContain(nombreTruco);
    }

    [Test]
    public async Task CicloCrud_ConRolAdmin_CreaEditaYDaDeBajaUnFunko()
    {
        // Arrange: acceso del admin y nombre único, para no tocarse con otros tests.
        await AyudanteHttp.IniciarSesionAdminAsync(_cliente);
        var nombre = $"Funko Test {Guid.NewGuid():N}"[..24];
        var nombreEditado = $"{nombre} Editado";

        var formulario = await _cliente.GetAsync("/Funkos/Alta");
        var token = AyudanteHttp.ExtraerToken(await formulario.Content.ReadAsStringAsync());

        // Act: alta
        var alta = await _cliente.PostAsync("/Funkos/Alta", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Nombre"] = nombre,
                ["Categoria"] = "Marvel",
                ["Anio"] = "2024",
                ["PrecioReferencia"] = "19.99",
                ["EsNovedad"] = "true",
                ["Etiquetas"] = "oferta"
            }));

        // Assert: el alta cierra con PRG y el funko sale en los datos del catálogo
        alta.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var datos = await _cliente.GetStringAsync("/Funkos/Datos");
        var id = BuscarIdPorNombre(datos, nombre);
        id.Should().BeGreaterThan(0);

        // Act: edición (la ruta y el campo oculto dicen lo mismo)
        var editar = await _cliente.PostAsync($"/Funkos/Editar/{id}", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["Id"] = id.ToString(),
                ["Nombre"] = nombreEditado,
                ["Categoria"] = "Cine",
                ["Anio"] = "2025",
                ["PrecioReferencia"] = "21.50",
                ["Imagen"] = "/images/funko-sin-imagen.svg"
            }));

        // Assert: la edición cierra con PRG y la ficha muestra el nombre nuevo
        editar.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var ficha = await _cliente.GetStringAsync($"/funkos/{id}");
        ficha.Should().Contain(nombreEditado);

        // Act: baja lógica
        var baja = await _cliente.PostAsync($"/Funkos/Baja/{id}", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token
            }));

        // Assert: la baja cierra con PRG y la ficha del funko deja de existir
        baja.StatusCode.Should().Be(HttpStatusCode.Redirect);
        var despues = await _cliente.GetAsync($"/funkos/{id}");
        despues.StatusCode.Should().Be(HttpStatusCode.NotFound, "la baja lógica lo saca del catálogo");
    }

    /// <summary>
    /// Busca en el JSON del catálogo el identificador del funko con ese nombre.
    /// </summary>
    /// <param name="json">Cuerpo de /Funkos/Datos.</param>
    /// <param name="nombre">Nombre del funko buscado.</param>
    /// <returns>Su identificador.</returns>
    private static long BuscarIdPorNombre(string json, string nombre)
    {
        using var documento = JsonDocument.Parse(json);

        foreach (var elemento in documento.RootElement.EnumerateArray())
        {
            var nombreElemento = (elemento.TryGetProperty("nombre", out var n) ? n.GetString()
                : elemento.TryGetProperty("Nombre", out var n2) ? n2.GetString() : null);

            if (nombreElemento != nombre)
            {
                continue;
            }

            return elemento.TryGetProperty("id", out var i) ? i.GetInt64()
                : elemento.GetProperty("Id").GetInt64();
        }

        throw new InvalidOperationException($"El funko '{nombre}' no aparece en /Funkos/Datos.");
    }
}
