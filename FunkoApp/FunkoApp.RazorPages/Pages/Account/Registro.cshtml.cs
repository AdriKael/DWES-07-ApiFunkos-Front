using System.ComponentModel.DataAnnotations;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages.Account;

/// <summary>
/// Alta de cuentas en la tienda: correo y clave, con Identity.
/// La política de claves (8 caracteres, con mayúscula, dígito y símbolo) la pone
/// Identity: un envío con una clave floja vuelve al formulario con sus avisos.
/// </summary>
/// <param name="userManager">Gestor de usuarios de Identity.</param>
/// <param name="signInManager">Gestor de accesos, para entrar tras el alta.</param>
public sealed class RegistroModel(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager) : PageModel
{
    /// <summary>Correo de la cuenta nueva.</summary>
    [BindProperty]
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ese correo no tiene buena pinta.")]
    public string Email { get; set; } = "";

    /// <summary>Clave de la cuenta nueva.</summary>
    [BindProperty]
    [Required(ErrorMessage = "La clave es obligatoria.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    /// <summary>Repeticón de la clave, para evitar errores de tecleo.</summary>
    [BindProperty]
    [Required(ErrorMessage = "Repite la clave.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Las dos claves no coinciden.")]
    public string Password2 { get; set; } = "";

    /// <summary>Pinta el formulario de alta.</summary>
<<<<<<< HEAD
    public void OnGet() { }
=======
    public void OnGet()
    {
    }
>>>>>>> dev

    /// <summary>
    /// Recibe el formulario: crea la cuenta y entra con ella (patrón PRG).
    /// </summary>
    /// <returns>302 a la portada, o la misma página con el error.</returns>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var usuario = new AppUser { UserName = Email, Email = Email, EmailConfirmed = true };
        var resultado = await userManager.CreateAsync(usuario, Password);

        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        // Alta y acceso juntos: el alta de la tienda ya deja entrar a su dueño.
        await signInManager.SignInAsync(usuario, isPersistent: false);
        TempData["Success"] = "Cuenta creada. ¡Bienvenido a FunkoVerse!";
        return RedirectToPage("/Index");
    }
}
