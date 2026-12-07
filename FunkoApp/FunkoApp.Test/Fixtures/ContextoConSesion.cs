using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace FunkoApp.Test.Fixtures;

/// <summary>
/// Construye un HttpContext de prueba con una <see cref="SesionFake"/> montada,
/// para poder probar servicios que piden la sesión de la petición (la cesta).
/// </summary>
public static class ContextoConSesion
{
    /// <summary>
    /// Crea el contexto con su sesión de prueba.
    /// </summary>
    /// <param name="sesion">Sesión que verá el servicio.</param>
    /// <returns>Un HttpContext listo para inyectar en HttpContextAccessor.</returns>
    public static HttpContext Crear(ISession sesion)
    {
        var contexto = new DefaultHttpContext();
        contexto.Features.Set<ISessionFeature>(new SesionFeatureFake(sesion));
        return contexto;
    }

    /// <summary>Característica de sesión que engancha la sesión de prueba al contexto.</summary>
    /// <param name="sesion">Sesión de prueba.</param>
    private sealed class SesionFeatureFake(ISession sesion) : ISessionFeature
    {
        /// <inheritdoc />
        public ISession Session { get; set; } = sesion;
    }
}
