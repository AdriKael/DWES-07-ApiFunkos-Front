using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FunkoApp.Test.Integration;

/// <summary>
/// Pequeños ayudantes para los tests de integración: extraer el token antifalsificación
/// del formulario y entrar con la cuenta del admin sembrada. Son los mismos pasos que
/// hace un navegador: GET del formulario, POST con su token y la cookie de la sesión.
/// </summary>
internal static class AyudanteHttp
{
    /// <summary>Credenciales del admin sembrado por UserSeeder.</summary>
    internal const string CorreoAdmin = "admin@funkoverse.es";
    internal const string ClaveAdmin = "Clave1234!";

    /// <summary>
    /// Extrae el token antifalsificación del HTML de un formulario.
    /// </summary>
    /// <param name="html">HTML de la página con el formulario.</param>
    /// <returns>El valor del campo __RequestVerificationToken.</returns>
    internal static string ExtraerToken(string html) =>
        Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;

    /// <summary>
    /// Entra con la cuenta del admin: GET del acceso, POST con el token y sus credenciales.
    /// Al terminar, el cliente ya lleva la cookie de identidad en sus peticiones.
    /// </summary>
    /// <param name="cliente">Cliente HTTP de la fábrica (con su tarro de cookies).</param>
    internal static async Task IniciarSesionAdminAsync(HttpClient cliente)
    {
        var acceso = await cliente.GetAsync("/Account/Login");
        var html = await acceso.Content.ReadAsStringAsync();
        var token = ExtraerToken(html);

        var respuesta = await cliente.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = CorreoAdmin,
            ["Password"] = ClaveAdmin,
            ["RememberMe"] = "false"
        }));

        // El acceso correcto contesta 302 (redirige al catálogo); un 200 sería el
        // formulario volviendo con el error de credenciales.
        if (respuesta.StatusCode != System.Net.HttpStatusCode.Redirect)
        {
            throw new InvalidOperationException("No se ha podido iniciar sesión con el admin sembrado.");
        }
    }

    /// <summary>
    /// Crea un cliente de la fábrica con su punto de entrada absoluto.
    /// </summary>
    /// <param name="fabrica">Fábrica de la visión bajo prueba.</param>
    /// <returns>Cliente HTTP con las cookies activadas.</returns>
    internal static HttpClient CrearCliente<TEntryPoint>(WebApplicationFactory<TEntryPoint> fabrica)
        where TEntryPoint : class =>
        fabrica.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false, // los 302 se comprueban como tales
            HandleCookies = true
        });
}
