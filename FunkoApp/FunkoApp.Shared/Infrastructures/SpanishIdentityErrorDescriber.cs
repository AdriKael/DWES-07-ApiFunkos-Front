using Microsoft.AspNetCore.Identity;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>
/// Traduce al español los errores de validación de contraseñas que genera Identity.
/// Se registra en la configuración compartida para que MVC y Razor Pages muestren
/// exactamente los mismos mensajes.
/// </summary>
public sealed class SpanishIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError PasswordTooShort(int length) => new()
    {
        Code = nameof(PasswordTooShort),
        Description = $"La contraseña debe tener al menos {length} caracteres."
    };

    public override IdentityError PasswordRequiresNonAlphanumeric() => new()
    {
        Code = nameof(PasswordRequiresNonAlphanumeric),
        Description = "La contraseña debe contener al menos un carácter especial (por ejemplo: !, @, # o _)."
    };

    public override IdentityError PasswordRequiresLower() => new()
    {
        Code = nameof(PasswordRequiresLower),
        Description = "La contraseña debe contener al menos una letra minúscula (a-z)."
    };

    public override IdentityError PasswordRequiresUpper() => new()
    {
        Code = nameof(PasswordRequiresUpper),
        Description = "La contraseña debe contener al menos una letra mayúscula (A-Z)."
    };

    public override IdentityError PasswordRequiresDigit() => new()
    {
        Code = nameof(PasswordRequiresDigit),
        Description = "La contraseña debe contener al menos un número (0-9)."
    };
}
