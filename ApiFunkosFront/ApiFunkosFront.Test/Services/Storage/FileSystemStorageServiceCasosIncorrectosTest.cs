using ApiFunkosFront.Errors;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace ApiFunkosFront.Tests.Services.Storage;

[TestFixture]
public class FileSystemStorageServiceCasosIncorrectosTest : FileSystemStorageServiceTestBase {
    [Test]
    public async Task SaveFileAsync_ArchivoNulo_RetornaErrorArchivoVacio() {
        // Arrange
        // Sin archivo en la peticion.

        // Act
        var result = await Service.SaveFileAsync(null!, Folder);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<StorageErrors.ArchivoVacioError>();
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Never());
    }

    [Test]
    public async Task SaveFileAsync_ArchivoVacio_RetornaErrorArchivoVacio() {
        // Arrange
        var archivo = CreateFormFile("vacio.png", length: 0);

        // Act
        var result = await Service.SaveFileAsync(archivo, Folder);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<StorageErrors.ArchivoVacioError>();
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Never());
    }

    [Test]
    public async Task SaveFileAsync_ArchivoMuyGrande_RetornaErrorArchivoMuyGrande() {
        // Arrange
        var archivo = CreateFormFile("grande.png", length: MaxFileSize + 1);

        // Act
        var result = await Service.SaveFileAsync(archivo, Folder);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<StorageErrors.ArchivoMuyGrandeError>();
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Never());
    }

    [Test]
    public async Task SaveFileAsync_ExtensionNoPermitida_RetornaErrorExtensionNoPermitida() {
        // Arrange
        var archivo = CreateFormFile("malware.exe", "application/octet-stream");

        // Act
        var result = await Service.SaveFileAsync(archivo, Folder);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<StorageErrors.ExtensionNoPermitidaError>();
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Never());
    }

    [Test]
    public async Task SaveFileAsync_TipoContenidoNoPermitido_RetornaErrorTipoContenidoNoPermitido() {
        // Arrange
        var archivo = CreateFormFile("documento.png", "application/pdf");

        // Act
        var result = await Service.SaveFileAsync(archivo, Folder);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<StorageErrors.TipoContenidoNoPermitidoError>();
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Never());
    }

    [Test]
    public async Task SaveFileAsync_NombreArchivoInvalido_RetornaErrorNombreArchivoInvalido() {
        // Arrange
        var archivo = CreateFormFile("imagen..png");

        // Act
        var result = await Service.SaveFileAsync(archivo, Folder);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().BeOfType<StorageErrors.NombreArchivoInvalidoError>();
        VerifyLog(LogLevel.Information, "Archivo guardado", Times.Never());
    }
}
