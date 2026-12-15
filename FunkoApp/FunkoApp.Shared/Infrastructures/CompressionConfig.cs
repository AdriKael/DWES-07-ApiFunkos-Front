using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de la compresión de las respuestas (punto 21, tarea 13 de la práctica):
/// Brotli y gzip con nivel Fastest y también en HTTPS. El middleware se engancha lo más
/// arriba del conducto para que comprima también lo que sale de la caché de salida.
/// </summary>
public static class CompressionConfig
{
    /// <summary>
    /// Registra la compresión de respuestas con sus dos proveedores.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddResponseCompressionConfig(this IServiceCollection services)
    {
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(["application/json"]);
        });

        // El nivel Fastest es el apropiado en una web viva: casi el mismo ahorro que el
        // máximo sin que el servidor se quede cosiendo mientras la red espera.
        services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);
        services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);

        return services;
    }

    /// <summary>
    /// Engancha la compresión en el conducto, la primera de todas.
    /// </summary>
    /// <param name="app">Aplicación web.</param>
    /// <returns>IApplicationBuilder para encadenar.</returns>
    public static IApplicationBuilder UseResponseCompressionConfig(this IApplicationBuilder app)
    {
        app.UseResponseCompression();
        return app;
    }
}
