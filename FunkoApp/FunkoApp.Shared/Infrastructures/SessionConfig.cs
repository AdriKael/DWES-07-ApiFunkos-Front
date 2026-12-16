namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de la sesión del visitante.
/// </summary>
public static class SessionConfig
{
    /// <summary>
    /// Registra la sesión con su almacén y sus cookies.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <param name="nombreCookie">Nombre de la cookie de sesión; cada visión pone la suya,
    /// porque las cookies ignoran el puerto y las dos visión se pisarían la sesión.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddSessionState(this IServiceCollection services, string nombreCookie)
    {
<<<<<<< HEAD
        services.AddDistributedMemoryCache();   // donde viven los datos: la cookie solo trae el id
=======
        // La implementación de IDistributedCache se registra en AddServices (Redis).
        // La sesión reutiliza ese mismo almacén, sin registrar una caché en memoria
        // que sustituiría accidentalmente a Redis en el contenedor de dependencias.
>>>>>>> dev
        services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(20);  // inactividad antes de caducar
            options.Cookie.Name = nombreCookie;              // cada visión con la suya
            options.Cookie.HttpOnly = true;                  // JavaScript no la lee
            options.Cookie.IsEssential = true;               // no se bloquea por el aviso de cookies
        });
        services.AddHttpContextAccessor();      // para que la cesta, servicio compartido, llegue a la sesión

        return services;
    }
}
