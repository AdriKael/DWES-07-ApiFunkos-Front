using FunkoApp.Shared.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Endpoints públicos compartidos por las dos visiones para consultar el catálogo.
/// </summary>
public static class PublicCatalogEndpointExtensions
{
    /// <summary>
    /// Expone el catálogo activo en JSON con Output Cache y Response Caching.
    /// No utiliza sesión, identidad ni carrito, por lo que su respuesta es pública.
    /// </summary>
    public static WebApplication MapPublicCatalogEndpoint(this WebApplication app)
    {
        app.MapGet("/api/catalogo", async (HttpContext http, ICatalogoService servicio, CancellationToken ct) =>
        {
            // ResponseCacheAttribute es metadata de MVC y no ejecuta su filtro en
            // Minimal APIs. Publicamos explícitamente la política HTTP para que
            // Response Caching y los clientes vean la misma cabecera en ambas vistas.
            http.Response.Headers.CacheControl = "public,max-age=60";
            return Results.Ok((await servicio.GetAllFunkosAsync(ct)).Where(funko => funko.Activo));
        })
            .CacheOutput("CatalogoPublico")
            .WithMetadata(new ResponseCacheAttribute
            {
                Duration = 60,
                Location = ResponseCacheLocation.Any,
                NoStore = false
            });

        return app;
    }
}
