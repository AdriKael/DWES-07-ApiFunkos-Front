using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace ApiFunkosFront.Tests.Services.Storage;

[TestFixture]
public class FileSystemStorageServiceCasosCorrectosTest : FileSystemStorageServiceTestBase {
    [Test]
    public async Task SaveFileAsync_ArchivoValido_GuardaElArchivoYRetornaLaRutaRelativa() {
        // Arrange
        var archivo = CreateFormFile("batman.png");

        // Act
        var result = await Service.SaveFileAsync(archivo, Folder);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().StartWith($"/uploads/{Folder}/");
        result.Value.Should().EndWith(".png");
        Service.FileExists(result.Value).Should().BeTrue();
    }

    [Test]
    public async Task SaveFileAsync_ArchivoValido_GeneraNombreUnicoEnCadaSubida() {
        // Arrange
        var archivo1 = CreateFormFile("funko.png");
        var archivo2 = CreateFormFile("funko.png");

        // Act
        var result1 = await Service.SaveFileAsync(archivo1, Folder);
        var result2 = await Service.SaveFileAsync(archivo2, Folder);

        // Assert
        result1.IsSuccess.Should().BeTrue();
        result2.IsSuccess.Should().BeTrue();
        result1.Value.Should().NotBe(result2.Value);
        Service.FileExists(result1.Value).Should().BeTrue();
        Service.FileExists(result2.Value).Should().BeTrue();
    }

    [Test]
    public async Task SaveFileAsync_ArchivoValido_RegistraElGuardadoEnElLog() {
        // Arrange
        var archivo = CreateFormFile("batman.png");

        // Act
        await Service.SaveFileAsync(archivo, Folder);

        // Assert
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Once());
    }

    [Test]
    public async Task DeleteFileAsync_ArchivoExistente_EliminaElArchivo() {
        // Arrange
        var guardado = await Service.SaveFileAsync(CreateFormFile("batman.png"), Folder);

        // Act
        var result = await Service.DeleteFileAsync(guardado.Value);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
        Service.FileExists(guardado.Value).Should().BeFalse();
        VerifyLog(LogLevel.Information, "Archivo eliminado", Times.Once());
    }

    [Test]
    public async Task DeleteFileAsync_ArchivoInexistente_NoDaError() {
        // Arrange
        var rutaInexistente = $"/uploads/{Folder}/no-existe.png";

        // Act
        var result = await Service.DeleteFileAsync(rutaInexistente);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
    }

    [Test]
    public void FileExists_ArchivoInexistente_RetornaFalse() {
        // Arrange
        var rutaInexistente = $"/uploads/{Folder}/no-existe.png";

        // Act
        var existe = Service.FileExists(rutaInexistente);

        // Assert
        existe.Should().BeFalse();
    }

    [Test]
    public void GetRelativePath_NombreDeArchivo_RetornaRutaDeSubida() {
        // Arrange
        const string Nombre = "batman.png";

        // Act
        var ruta = Service.GetRelativePath(Nombre, Folder);

        // Assert
        ruta.Should().Be($"/uploads/{Folder}/{Nombre}");
    }
}
