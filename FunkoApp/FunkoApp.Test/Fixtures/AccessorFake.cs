using Microsoft.AspNetCore.Http;

namespace FunkoApp.Test.Fixtures;

/// <summary>
/// Acceso al HttpContext de prueba: un <see cref="IHttpContextAccessor"/> con una
/// propiedad normal, sin el AsyncLocal del accessor real (que se filtra entre tests).
/// El HttpContext que se le asigne es el que verá el servicio; si no se le asigna
/// ninguno, se comporta como "sin petición detrás".
/// </summary>
public class AccessorFake : IHttpContextAccessor
{
    /// <inheritdoc />
<<<<<<< HEAD
    public HttpContext? HttpContext { get; set; }
=======
    public HttpContext? HttpContext
    {
        get; set;
    }
>>>>>>> dev
}
