using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>
/// Semilla de usuarios de Identity: crea el rol Admin y su cuenta de prueba.
/// Es una clase inyectable con un <c>SeedAsync()</c> y no un método estático: así puede
/// usar el gestor de usuarios y el logger como cualquier otro servicio.
/// La resuelve DatabaseInitializationExtensions antes que la del catálogo.
/// </summary>
/// <param name="usuarios">Gestor de usuarios de Identity.</param>
/// <param name="roles">Gestor de roles de Identity.</param>
/// <param name="logger">Logger para dejar constancia de lo que se siembra.</param>
public class UserSeeder(
    UserManager<AppUser> usuarios,
    RoleManager<IdentityRole> roles,
    ILogger<UserSeeder> logger)
{
    /// <summary>Rol de quien gestiona la tienda.</summary>
    public const string RolAdmin = "Admin";

    /// <summary>
    /// Siembra los usuarios solo si no hay ninguno: recargar la app no duplica cuentas.
    /// </summary>
    /// <returns>Tarea asíncrona.</returns>
    public async Task SeedAsync()
    {
        if (await usuarios.Users.AnyAsync())
        {
            return;
        }

        logger.LogInformation("Siembrando los usuarios de ejemplo");

        if (!await roles.RoleExistsAsync(RolAdmin))
        {
            await roles.CreateAsync(new IdentityRole(RolAdmin));
        }

        // La política de claves del ejemplo: 8 caracteres con mayúscula, dígito y símbolo.
        // "Clave1234!" la cumple.
        var admin = new AppUser
        {
            UserName = "admin@funkoverse.es",
            Email = "admin@funkoverse.es",
            EmailConfirmed = true
        };

        var resultado = await usuarios.CreateAsync(admin, "Clave1234!");

        if (resultado.Succeeded)
        {
            await usuarios.AddToRoleAsync(admin, RolAdmin);
            logger.LogInformation("Usuario admin@funkoverse.es creado con el rol {Rol}", RolAdmin);
        }
        else
        {
            logger.LogWarning("No se pudo crear el usuario admin: {Errores}",
                string.Join(", ", resultado.Errors.Select(e => e.Description)));
        }
    }
}
