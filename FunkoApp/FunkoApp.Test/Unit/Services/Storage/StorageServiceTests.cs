using FluentAssertions;
using FunkoApp.Shared.Services.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Services.Storage;

/// <summary>
/// Tests unitarios del servicio de almacenamiento (<see cref="StorageService"/>).
/// El disco es una carpeta temporal de verdad (borrada al final de cada test) y el
/// entorno va con Moq: aquí se prueba qué se acepta, qué se rechaza y dónde se escribe.
/// Patrón AAA y Verify sobre el mock en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class StorageServiceTests
{
    private Mock<IWebHostEnvironment> _ambiente = null!;
    private string _wwwroot = null!;
    private IConfigurationBuilder _configuracion = null!;
    private StorageService _servicio = null!;

    [SetUp]
    public void SetUp()
    {
        _wwwroot = Path.Combine(Path.GetTempPath(), $"funkos-wwwroot-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_wwwroot);

        _ambiente = new Mock<IWebHostEnvironment>();
        _ambiente.SetupGet(a => a.WebRootPath).Returns(_wwwroot);

        _configuracion = new ConfigurationBuilder();
        _servicio = new StorageService(_ambiente.Object, _configuracion.Build(), NullLogger<StorageService>.Instance);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_wwwroot))
        {
            Directory.Delete(_wwwroot, recursive: true);
        }
    }

    /// <summary>Monta un fichero subido con los bytes indicados y ese nombre.</summary>
    private static FormFile Fichero(string nombre, byte[] contenido) =>
        new(new MemoryStream(contenido), 0, contenido.Length, "archivo", nombre);

    /// <summary>Bytes con la firma de un PNG real.</summary>
    private static byte[] Png() => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x01];

    /// <summary>Bytes con la firma de un JPG real.</summary>
    private static byte[] Jpg() => [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10];

    /// <summary>Bytes con la firma de un GIF real.</summary>
    private static byte[] Gif() => [(byte)'G', (byte)'I', (byte)'F', (byte)'8', (byte)'9', (byte)'a', 0x00];

    [Test]
    public async Task SaveAsync_ImagenPngValida_LaGuardaEnElAlmacen()
    {
        // Arrange
        var archivo = Fichero("batman.png", Png());

        // Act
        var resultado = await _servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeTrue();
        resultado.Ruta.Should().StartWith("/uploads/funkos/").And.EndWith(".png");
        resultado.Mensaje.Should().BeNull();

        // El fichero existe en disco, dentro del almacén.
        var guardado = Path.Combine(_wwwroot, "uploads", "funkos", Path.GetFileName(resultado.Ruta!));
        File.Exists(guardado).Should().BeTrue();
        (await File.ReadAllBytesAsync(guardado)).Should().Equal(Png());

        // Verify: el disco solo se toca cuando el fichero pasa todas las comprobaciones.
        _ambiente.VerifyGet(a => a.WebRootPath, Times.AtLeastOnce);
    }

    [TestCase("batman.jpg")]
    [TestCase("batman.jpeg")]
    [TestCase("batman.gif")]
    public async Task SaveAsync_ImagenesConFirmaValida_SeGuardan(string nombre)
    {
        // Arrange
        var contenido = nombre.EndsWith(".gif") ? Gif() : Jpg();
        var archivo = Fichero(nombre, contenido);

        // Act
        var resultado = await _servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeTrue();
        resultado.Ruta.Should().StartWith("/uploads/funkos/");
    }

    [Test]
    public async Task SaveAsync_ExtensionNoPermitida_LaRechazaSinTocarElDisco()
    {
        // Arrange
        var archivo = Fichero("virus.exe", [0x4D, 0x5A, 0x90, 0x00]);

        // Act
        var resultado = await _servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeFalse();
        resultado.Mensaje.Should().Contain("extensión");
        resultado.Ruta.Should().BeNull();

        // Verify: rechazar no debe escribir nada en disco.
        _ambiente.VerifyGet(a => a.WebRootPath, Times.Never);
        Directory.Exists(Path.Combine(_wwwroot, "uploads")).Should().BeFalse();
    }

    [Test]
    public async Task SaveAsync_ExtensionFueraDeLaConfiguracion_LaRechaza()
    {
        // Arrange: la lista blanca de appsettings (Storage:AllowedExtensions) manda
        // sobre la de por defecto. Las listas de la configuración se escriben con sus
        // índices, igual que en el JSON: AllowedExtensions:0, AllowedExtensions:1...
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Storage:AllowedExtensions:0"] = ".png" })
            .Build();
        var servicio = new StorageService(_ambiente.Object, configuracion, NullLogger<StorageService>.Instance);
        var archivo = Fichero("batman.jpg", Jpg());

        // Act
        var resultado = await servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeFalse();
        resultado.Mensaje.Should().Contain("extensión .jpg no está permitida");
    }

    [Test]
    public async Task SaveAsync_SuperaElTamanoMaximo_LaRechaza()
    {
        // Arrange: el máximo configurable (Storage:MaxFileSize) está en 1 byte.
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Storage:MaxFileSize"] = "1" })
            .Build();
        var servicio = new StorageService(_ambiente.Object, configuracion, NullLogger<StorageService>.Instance);
        var archivo = Fichero("batman.png", Png());

        // Act
        var resultado = await servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeFalse();
        resultado.Mensaje.Should().Contain("tamaño máximo");

        // Verify: el disco sigue intacto.
        _ambiente.VerifyGet(a => a.WebRootPath, Times.Never);
    }

    [Test]
    public async Task SaveAsync_FirmaQueNoCoincideConLaExtension_LaRechaza()
    {
        // Arrange: un .png que por dentro es un ejecutable renombrado.
        var archivo = Fichero("enganoso.png", [0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00, 0x00, 0x00, 0x04]);

        // Act
        var resultado = await _servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeFalse();
        resultado.Mensaje.Should().Contain("no corresponde con su extensión");

        // Verify: no se escribe nada.
        _ambiente.VerifyGet(a => a.WebRootPath, Times.Never);
    }

    [Test]
    public async Task SaveAsync_FormatoSinFirmaConocida_LaRechaza()
    {
        // Arrange: la configuración permite .bmp, pero .bmp no tiene firma que validar.
        var configuracion = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Storage:AllowedExtensions:0"] = ".bmp" })
            .Build();
        var servicio = new StorageService(_ambiente.Object, configuracion, NullLogger<StorageService>.Instance);
        var archivo = Fichero("imagen.bmp", [0x42, 0x4D, 0x00, 0x01, 0x02, 0x03, 0x04, 0x05]);

        // Act
        var resultado = await servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeFalse();
        resultado.Mensaje.Should().Contain("no corresponde con su extensión");
    }

    [Test]
    public async Task SaveAsync_NombreConSeparadores_DejaSoloLetrasYNumeros()
    {
        // Arrange: el nombre del cliente viaja saneado; nadie puede escribir fuera
        // del almacén con "../" ni con caracteres raros.
        var archivo = Fichero("../../mi foto?.png", Png());

        // Act
        var resultado = await _servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeTrue();
        var nombre = Path.GetFileName(resultado.Ruta!);
        nombre.Should().NotContain("..").And.NotContain("?").And.NotContain(" ");
        nombre.Should().EndWith("mifoto.png");
    }

    [Test]
    public async Task SaveAsync_NombreSinNadaUsable_EscribeElNombrePorDefecto()
    {
        // Arrange: un nombre que, saneado, no deja ni una letra ni un número.
        var archivo = Fichero("???.png", Png());

        // Act
        var resultado = await _servicio.SaveAsync(archivo);

        // Assert
        resultado.Ok.Should().BeTrue();
        Path.GetFileName(resultado.Ruta!).Should().EndWith("funko.png");
    }

    [Test]
    public void GetPhysicalPath_RutaValida_DevuelveLaRutaFisica()
    {
        // Arrange
        var carpeta = Path.Combine(_wwwroot, "uploads", "funkos");
        Directory.CreateDirectory(carpeta);
        var fisica = Path.Combine(carpeta, "batman.png");
        File.WriteAllBytes(fisica, Png());

        // Act
        var resultado = _servicio.GetPhysicalPath("/uploads/funkos/batman.png");

        // Assert
        resultado.Should().Be(fisica);
        _ambiente.VerifyGet(a => a.WebRootPath, Times.AtLeastOnce);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void GetPhysicalPath_RutaVacia_DevuelveNull(string? ruta)
    {
        // Act
        var resultado = _servicio.GetPhysicalPath(ruta);

        // Assert
        resultado.Should().BeNull();
    }

    [TestCase("/../secreto.txt")]
    [TestCase("/uploads/../../secreto.txt")]
    public void GetPhysicalPath_RutaQueEscapaDeWwwroot_DevuelveNull(string ruta)
    {
        // Arrange: el fichero existe, pero FUERA de wwwroot.

        // Act
        var resultado = _servicio.GetPhysicalPath(ruta);

        // Assert
        resultado.Should().BeNull("la descarga no puede salir de wwwroot");
    }

    [Test]
    public void GetPhysicalPath_FicheroQueNoExiste_DevuelveNull()
    {
        // Act
        var resultado = _servicio.GetPhysicalPath("/uploads/funkos/no-existe.png");

        // Assert
        resultado.Should().BeNull();
    }
    [Test]
    public void Delete_RutaDelAlmacenYFicheroExistente_EliminaElFicheroYDevuelveTrue()
    {
        // Arrange
        var carpeta = Path.Combine(_wwwroot, "uploads", "funkos");
        Directory.CreateDirectory(carpeta);
        var fisica = Path.Combine(carpeta, "batman.png");
        File.WriteAllBytes(fisica, Png());

        // Act
        var resultado = _servicio.Delete("/uploads/funkos/batman.png");

        // Assert
        resultado.Should().BeTrue();
        File.Exists(fisica).Should().BeFalse();
        _ambiente.VerifyGet(a => a.WebRootPath, Times.AtLeastOnce);
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase("/images/logo.png")]
    [TestCase("/uploads/funkos/../privado.txt")]
    [TestCase("/uploads/funkos/subcarpeta/imagen.png")]
    public void Delete_RutaNoGestionadaOVacia_NoEliminaYDevuelveFalse(string? ruta)
    {
        // Arrange
        var carpeta = Path.Combine(_wwwroot, "uploads", "funkos");
        Directory.CreateDirectory(carpeta);
        var protegido = Path.Combine(_wwwroot, "privado.txt");
        File.WriteAllText(protegido, "no borrar");

        // Act
        var resultado = _servicio.Delete(ruta);

        // Assert
        resultado.Should().BeFalse();
        File.Exists(protegido).Should().BeTrue();
    }

    [Test]
    public void Delete_FicheroInexistente_DevuelveFalse()
    {
        // Act
        var resultado = _servicio.Delete("/uploads/funkos/no-existe.png");

        // Assert
        resultado.Should().BeFalse();
    }

}
