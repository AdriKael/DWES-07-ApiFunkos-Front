namespace ApiFunkosFront.SignalR.Models.Auth;

/// <summary>
/// Respuesta real del endpoint POST api/auth/login de ApiFunkos.
/// </summary>
public sealed class LoginResponse {
    public string Token { get; set; } = string.Empty;
}
