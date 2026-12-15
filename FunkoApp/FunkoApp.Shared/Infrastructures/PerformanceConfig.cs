using Microsoft.AspNetCore.ResponseCompression;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración compartida de caché y compresión HTTP para las dos visiones.
/// </summary>
public static class PerformanceConfig
{
    /// <summary>
    /// Registra Output Cache, Response Caching y compresión GZIP.
    /// </summary>
    public static IServiceCollection AddPerformanceFeatures(this IServiceCollection services)
    {
        services.AddOutputCache(options =>
        {
            // La política solo se aplica al endpoint público del catálogo.
            // No se utiliza globalmente porque las páginas contienen sesión, usuario y carrito.
            options.AddPolicy("CatalogoPublico", policy =>
                policy.Expire(TimeSpan.FromSeconds(60)));
        });

        services.AddResponseCaching();

        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.Providers.Add<GzipCompressionProvider>();
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes
                .Concat(["application/json"]);
        });

        return services;
    }

    /// <summary>
    /// Añade Response Caching y Output Cache después de autenticación/autorización.
    /// La compresión se instala por separado antes de los archivos estáticos.
    /// </summary>
    public static WebApplication UsePerformanceCaching(this WebApplication app)
    {
        app.UseResponseCaching();
        app.UseOutputCache();
        return app;
    }
}
