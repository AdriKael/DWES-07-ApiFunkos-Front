using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Account;

/// <summary>
/// Página de acceso de la tienda: correo y clave, con Identity.
/// Su ruta es /Account/Login, que es exactamente la que espera el LoginPath
/// de la cookie de identidad configurada en AuthenticationConfig.
/// </summary>
/// <param name="signInManager">Gestor de accesos de Identity.</param>
public sealed class LoginModel(SignInManager<AppUser> signInManager) : PageModel
{
    /// <summary>Correo de la cuenta.</summary>
    [BindProperty]
    public string Email { get; set; } = "";

    /// <summary>Clave de la cuenta.</summary>
    [BindProperty]
    public string Password { get; set; } = "";

    /// <summary>Si la cookie debe sobrevivir al cerrar el navegador.</summary>
    [BindProperty]
<<<<<<< HEAD
    public bool RememberMe { get; set; }

    /// <summary>Pinta el formulario de acceso.</summary>
    public void OnGet() { }
=======
    public bool RememberMe
    {
        get; set;
    }

    /// <summary>Pinta el formulario de acceso.</summary>
    public void OnGet()
    {
    }
>>>>>>> dev

    /// <summary>
    /// Recibe el formulario. PasswordSignInAsync comprueba el hash de la clave contra la
    /// base y, si coincide, escribe la cookie de identidad y devuelve un 302.
    /// </summary>
    /// <returns>302 a la portada, o la misma página con el error.</returns>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await signInManager.PasswordSignInAsync(
            Email, Password, RememberMe, lockoutOnFailure: false);

        if (resultado.Succeeded)
        {
            return RedirectToPage("/Index");
        }

        // Un solo mensaje para correo y clave: decir cuál de los dos falló ayudaría a
        // un atacante a adivinar correos válidos.
        ModelState.AddModelError(string.Empty, "El correo o la clave no son correctos");
        return Page();
    }
}
