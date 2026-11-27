using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ApiFunkosFront.SignalR.Models.Auth;
using ApiFunkosFront.SignalR.Services.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApiFunkosFront.SignalR.Pages.Auth;

public class LoginModel(AuthApiService authApiService) : PageModel {
    [BindProperty]
    public LoginRequest LoginRequest { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken) {
        if (!ModelState.IsValid)
            return Page();

        try {
            var response = await authApiService.LoginAsync(LoginRequest, cancellationToken);

            if (response is null || string.IsNullOrWhiteSpace(response.Token)) {
                ErrorMessage = "El nombre de usuario o la contraseña no son correctos.";
                return Page();
            }

            var claims = CreateClaimsFromToken(response.Token, out var expiresAt);
            var role = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (role is not ("Administrador" or "Usuario")) {
                ErrorMessage = "El usuario no tiene un rol válido para acceder a las notificaciones.";
                return Page();
            }

            claims.Add(new Claim("access_token", response.Token));

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties {
                IsPersistent = false,
                ExpiresUtc = expiresAt,
                AllowRefresh = false
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties);

            return RedirectToPage("/Notificaciones");
        }
        catch (HttpRequestException) {
            ErrorMessage = "No se ha podido conectar con ApiFunkos. Comprueba que la API está iniciada.";
            return Page();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested) {
            ErrorMessage = "La API ha tardado demasiado en responder.";
            return Page();
        }
        catch (Exception) {
            ErrorMessage = "No se ha podido procesar la respuesta de autenticación.";
            return Page();
        }
    }

    private static List<Claim> CreateClaimsFromToken(string token, out DateTimeOffset expiresAt) {
        // El JWT lo genera ApiFunkos. Se leen sus claims para crear la cookie del cliente;
        // la firma y la autorización se vuelven a validar en el Hub de la API.
        var parts = token.Split('.');
        if (parts.Length != 3)
            throw new InvalidOperationException("El token JWT recibido no tiene un formato válido.");

        var payloadBytes = DecodeBase64Url(parts[1]);
        using var document = JsonDocument.Parse(payloadBytes);
        var payload = document.RootElement;

        var userId = ReadClaim(payload, "nameid", ClaimTypes.NameIdentifier, "sub");
        var username = ReadClaim(payload, "unique_name", ClaimTypes.Name, "name");
        var role = ReadClaim(payload, "role", ClaimTypes.Role);

        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(role))
            throw new InvalidOperationException("El token no contiene el identificador o el rol del usuario.");

        if (!payload.TryGetProperty("exp", out var expiration) ||
            !expiration.TryGetInt64(out var unixExpiration))
            throw new InvalidOperationException("El token no contiene una fecha de expiración válida.");

        expiresAt = DateTimeOffset.FromUnixTimeSeconds(unixExpiration);

        if (expiresAt <= DateTimeOffset.UtcNow)
            throw new InvalidOperationException("El token recibido ha caducado.");

        var claims = new List<Claim> {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Role, role)
        };

        if (!string.IsNullOrWhiteSpace(username))
            claims.Add(new Claim(ClaimTypes.Name, username));

        return claims;
    }

    private static string? ReadClaim(JsonElement payload, params string[] names) {
        foreach (var name in names) {
            if (payload.TryGetProperty(name, out var value) &&
                value.ValueKind == JsonValueKind.String)
                return value.GetString();
        }

        return null;
    }

    private static byte[] DecodeBase64Url(string value) {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
        return Convert.FromBase64String(base64);
    }
}
