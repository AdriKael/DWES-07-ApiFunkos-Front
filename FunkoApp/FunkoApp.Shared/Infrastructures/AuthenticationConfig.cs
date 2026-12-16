using FunkoApp.Shared.Data;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Configuración de ASP.NET Core Identity con cookie de acceso.
/// La colección de servicios es la misma para las dos visiones: solo cambia el nombre
/// de la cookie, que se recibe como parámetro. Las cookies ignoran el puerto, así que
/// con la misma cookie las dos visión se pisarían la identidad al alternar entre una y otra.
/// </summary>
public static class AuthenticationConfig
{
    /// <summary>
    /// Registra Identity sobre el contexto del catálogo y configura su cookie.
    /// </summary>
    /// <param name="services">Colección de servicios.</param>
    /// <param name="vista">Nombre de la visión: "MVC" o "RazorPages"; va al final de la cookie.</param>
    /// <returns>IServiceCollection para encadenar.</returns>
    public static IServiceCollection AddIdentityCookies(this IServiceCollection services, string vista)
    {
        services.AddIdentity<AppUser, IdentityRole>(options =>
        {
            // Política de contraseña del ejemplo: 8 caracteres como mínimo, con
            // mayúscula, dígito y símbolo. "Clave1234!" de la semilla la cumple.
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = true;

            // Dos usuarios no pueden compartir correo.
            options.User.RequireUniqueEmail = true;
        })
        .AddErrorDescriber<SpanishIdentityErrorDescriber>()
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // La cookie de identidad de la aplicación, con nombre propio de cada visión.
        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = $".AspNetCore.Identity.Application.{vista}";
            options.Cookie.HttpOnly = true;
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
            options.SlidingExpiration = true;
        });

        return services;
    }
}
