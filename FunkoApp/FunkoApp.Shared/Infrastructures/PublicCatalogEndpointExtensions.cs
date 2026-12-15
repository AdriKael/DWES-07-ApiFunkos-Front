using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Endpoints públicos compartidos por las dos visiones para consultar el catálogo.
/// </summary>
public static class PublicCatalogEndpointExtensions
{
    /// <summary>
    /// Expone el catálogo activo en JSON con caché de salida (política <c>funkos</c>) y
    /// su cabecera de caché HTTP. No utiliza sesión, identidad ni carrito, por lo que su
    /// respuesta es pública.
    /// </summary>
    /// <param name="app">Aplicación web.</param>
    /// <returns>WebApplication para encadenar.</returns>
    public static WebApplication MapPublicCatalogEndpoint(this WebApplication app)
    {
        app.MapGet("/api/catalogo", async (IFunkoService servicio, HttpContext contexto, CancellationToken ct) =>
        {
            // Cabecera de caché HTTP: el ResponseCacheAttribute es un filtro de MVC y en
            // un endpoint mínimo no se ejecuta, así que la cabecera se escribe aquí (tarea 13).
            contexto.Response.Headers.CacheControl =
                $"public, max-age={OutputCacheConfig.SegundosCaducidad}";

            return Results.Ok((await servicio.GetAllAsync(ct)).Where(funko => funko.Activo));
        })
        // Caché de salida: la respuesta entera se sirve sin ejecutar el handler mientras
        // vive la caducidad, y se vacía con la etiqueta en cuanto se escribe el catálogo.
        .CacheOutput(OutputCacheConfig.Etiqueta);

        return app;
    }
}
