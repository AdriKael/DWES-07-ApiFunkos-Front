using System.ComponentModel.DataAnnotations;

namespace ApiFunkosFront.SignalR.Models.Auth;

public class LoginRequest {
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
