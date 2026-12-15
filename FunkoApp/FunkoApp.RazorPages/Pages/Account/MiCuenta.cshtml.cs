using System.ComponentModel.DataAnnotations;
using FunkoApp.Shared.Data.Seed;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Account;

/// <summary>
/// Mi zona de la tienda: el perfil de quien se ha identificado (el correo con el que
/// entró) y el cambio de contraseña, con Identity. Es la página MiCuenta de la
/// gestión de cuentas: el perfil se lee de la cookie de identidad y la contraseña se
/// cambia con el gestor de usuarios, que vuelve a aplicar la política de claves.
/// El [Authorize] va en la página entera: en Razor Pages la autorización se aplica a
/// la página, no a un handler suelto.
/// </summary>
/// <param name="userManager">Gestor de usuarios de Identity.</param>
/// <param name="signInManager">Gestor de accesos, para refrescar la cookie al cambiar la clave.</param>
[Authorize]
public sealed class MiCuentaModel(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : PageModel
{
    /// <summary>Clave actual de la cuenta, para comprobar que quien cambia es su dueño.</summary>
    [BindProperty]
    [Required(ErrorMessage = "Escribe tu contraseña actual.")]
    [DataType(DataType.Password)]
    public string ClaveActual { get; set; } = "";

    /// <summary>Clave nueva.</summary>
    [BindProperty]
    [Required(ErrorMessage = "Escribe la contraseña nueva.")]
    [DataType(DataType.Password)]
    public string ClaveNueva { get; set; } = "";

    /// <summary>Repeticón de la clave nueva, para evitar errores de tecleo.</summary>
    [BindProperty]
    [Required(ErrorMessage = "Repite la contraseña nueva.")]
    [DataType(DataType.Password)]
    [Compare(nameof(ClaveNueva), ErrorMessage = "Las dos claves nuevas no coinciden.")]
    public string ClaveNueva2 { get; set; } = "";

    /// <summary>Correo de la cuenta conectada. No se guarda en la vista: lo trae la cookie.</summary>
    public string Correo => User.Identity?.Name ?? "";

    /// <summary>Si la cuenta conectada es de la tienda (rol Admin).</summary>
    public bool EsAdmin => User.IsInRole(UserSeeder.RolAdmin);

    /// <summary>
    /// Pinta la zona personal. Si la cookie ya no vale, manda al acceso.
    /// </summary>
    /// <returns>La propia página, o 302 al acceso.</returns>
    public async Task<IActionResult> OnGetAsync()
    {
        var usuario = await userManager.GetUserAsync(User);

        if (usuario is null)
        {
            return RedirectToPage("/Account/Login");
        }

        return Page();
    }

    /// <summary>
    /// Cambia la contraseña de la cuenta conectada (patrón PRG).
    /// Primero el ModelState: ahí viven las DataAnnotations del formulario (la
    /// repetición que no coincide, los campos vacíos); después Identity vuelve a
    /// aplicar su política de claves y una clave floja llega como error de la cuenta.
    /// </summary>
    /// <returns>La propia página con el aviso, o 302 a la propia zona con el éxito.</returns>
    public async Task<IActionResult> OnPostCambiarClaveAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var usuario = await userManager.GetUserAsync(User);

        if (usuario is null)
        {
            return RedirectToPage("/Account/Login");
        }

        var resultado = await userManager.ChangePasswordAsync(usuario, ClaveActual, ClaveNueva);

        if (!resultado.Succeeded)
        {
            ViewData["Error"] = string.Join(" ", resultado.Errors.Select(e => e.Description));
            return Page();
        }

        // La clave cambió el sello de la cuenta: se refresca la cookie para que la
        // identidad siga en regla hasta cerrar la sesión.
        await signInManager.RefreshSignInAsync(usuario);
        TempData["Success"] = "Contraseña cambiada correctamente.";
        return RedirectToPage();
    }
}
