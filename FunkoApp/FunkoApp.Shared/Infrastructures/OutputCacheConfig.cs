namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de la caché de salida (punto 21, tarea 13 de la práctica): guarda la
/// respuesta entera del catálogo público y la devuelve sin ejecutar la página ni el
/// handler mientras vive la caducidad. La política nombrada lleva la etiqueta con la que
/// se vacía al escribir y la variación por Cookie, para que cada navegador tenga su
/// propia entrada: las páginas pintan datos del visitante (carrito, sesión e identidad).
/// </summary>
public static class OutputCacheConfig
{
    /// <summary>Nombre de la política y etiqueta con la que se vacía la caché al escribir.</summary>
    public const string Etiqueta = "funkos";

    /// <summary>Segundos que la respuesta vive en la caché de salida.</summary>
    public const int SegundosCaducidad = 60;

    /// <summary>
    /// Registra la caché de salida con su política y la caché HTTP del endpoint público,
    /// que publica su Cache-Control para que el cliente y los proxys la aprovechen.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddOutputCacheConfig(this IServiceCollection services)
    {
        services.AddResponseCaching();

        services.AddOutputCache(options =>
        {
            options.AddPolicy(Etiqueta, politica => politica
                .Expire(TimeSpan.FromSeconds(SegundosCaducidad))
                .Tag(Etiqueta)
                .SetVaryByHeader(new[] { "Cookie" }));
        });

        return services;
    }

    /// <summary>
    /// Engancha la caché de salida en el conducto. Va después del enrutador (solo así
    /// conoce el endpoint que va a servir) y fuera de la sesión (tarea 13).
    /// </summary>
    /// <param name="app">Aplicación web.</param>
    /// <returns>IApplicationBuilder para encadenar.</returns>
    public static IApplicationBuilder UseOutputCacheConfig(this IApplicationBuilder app)
    {
        app.UseResponseCaching();
        app.UseOutputCache();
        return app;
    }
}
