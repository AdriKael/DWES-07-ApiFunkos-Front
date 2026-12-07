using Microsoft.AspNetCore.Identity;

namespace FunkoApp.Shared.Models;

/// <summary>
/// Usuario de Identity: la cuenta con la que se entra en la tienda.
/// El correo es el nombre de acceso y la clave se guarda hasheada por Identity.
/// </summary>
public class AppUser : IdentityUser
{
}
