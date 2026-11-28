using ApiFunkosFront.Services.Implementations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;

namespace ApiFunkosFront.Tests.Services.Storage;

public abstract class FileSystemStorageServiceTestBase {
    protected const string Folder = "funkos";
    protected const long MaxFileSize = 5 * 1024 * 1024;

    protected string RootFolder = null!;
    protected Mock<ILogger<FileSystemStorageService>> Logger = null!;
    protected FileSystemStorageService Service = null!;

    [SetUp]
    public void SetUp() {
        RootFolder = Path.Combine(Path.GetTempPath(), $"uploads_{Guid.NewGuid():N}");

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> {
                ["Storage:UploadPath"] = "uploads",
                ["Storage:MaxFileSize"] = MaxFileSize.ToString(),
                ["Storage:AllowedExtensions:0"] = ".jpg",
                ["Storage:AllowedExtensions:1"] = ".jpeg",
                ["Storage:AllowedExtensions:2"] = ".png",
                ["Storage:AllowedExtensions:3"] = ".gif",
                ["Storage:AllowedExtensions:4"] = ".webp",
                ["Storage:AllowedContentTypes:0"] = "image/jpeg",
                ["Storage:AllowedContentTypes:1"] = "image/png",
                ["Storage:AllowedContentTypes:2"] = "image/gif",
                ["Storage:AllowedContentTypes:3"] = "image/webp"
            })
            .Build();

        Logger = new Mock<ILogger<FileSystemStorageService>>();

        var environment = new Mock<IWebHostEnvironment>();
        environment.Setup(e => e.ContentRootPath).Returns(RootFolder);
        environment.Setup(e => e.WebRootPath).Returns(RootFolder);

        Service = new FileSystemStorageService(configuration, Logger.Object, environment.Object);
    }

    [TearDown]
    public void TearDown() {
        if (Directory.Exists(RootFolder))
            Directory.Delete(RootFolder, recursive: true);
    }

    protected static IFormFile CreateFormFile(string fileName = "funko.png", string contentType = "image/png",
        long length = 1024) {
        var stream = new MemoryStream(new byte[length]);

        return new FormFile(stream, 0, stream.Length, "archivo", fileName) {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };
    }

    protected void VerifyLog(LogLevel level, string text, Times times) {
        Logger.Verify(l => l.Log(
            level,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v != null && v.ToString()!.Contains(text)),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()), times);
    }
}
