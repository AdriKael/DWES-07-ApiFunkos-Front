using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Account;

/// <summary>
/// Cierre de sesión: borra la identidad del visitante.
/// SignOutAsync elimina la cookie de identidad y la página redirige a la portada.
/// </summary>
/// <param name="signInManager">Gestor de accesos de Identity.</param>
public sealed class SalirModel(SignInManager<AppUser> signInManager) : PageModel
{
    /// <summary>
    /// Handler que responde al GET de salida: borra la identidad y vuelve a la portada.
    /// </summary>
    /// <returns>302 a la portada.</returns>
    public async Task<IActionResult> OnGetAsync()
    {
        await signInManager.SignOutAsync();
        return RedirectToPage("/Index");
    }
}
