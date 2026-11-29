using System.Security.Claims;
using System.Text.Json;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApiFunkosFront.Web.Pages.Auth;

public sealed class LoginModel(IHttpClientFactory factory, ILogger<LoginModel> logger) : PageModel
{
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    public string? Error { get; private set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Introduce tu usuario y contraseña.";
            return Page();
        }

        try
        {
            var client = factory.CreateClient("ApiFunkos");
            using var response = await client.PostAsJsonAsync("api/auth/login",
                new { username = Username, password = Password }, ct);

            if (!response.IsSuccessStatusCode)
            {
                Error = "Usuario o contraseña incorrectos.";
                return Page();
            }

            using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            var token = json.RootElement.GetProperty("token").GetString();
            if (string.IsNullOrWhiteSpace(token))
            {
                Error = "La API no ha devuelto un token válido.";
                return Page();
            }

            var tokenParts = token.Split('.');
            if (tokenParts.Length != 3)
            {
                Error = "La API ha devuelto un token con formato no válido.";
                return Page();
            }

            var payload = tokenParts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var claimsJson = JsonDocument.Parse(Convert.FromBase64String(payload));
            var role = GetClaimValue(claimsJson.RootElement,
                ClaimTypes.Role, "role", "http://schemas.microsoft.com/ws/2008/06/identity/claims/role");
            var userId = GetClaimValue(claimsJson.RootElement,
                ClaimTypes.NameIdentifier, "nameid", "sub",
                "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (!string.Equals(role, "Administrador", StringComparison.OrdinalIgnoreCase))
            {
                Error = "Esta zona está reservada al administrador.";
                return Page();
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                Error = "El token no contiene el identificador del administrador.";
                return Page();
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId),
                new(ClaimTypes.Name, Username),
                new(ClaimTypes.Role, role!),
                new("access_token", token)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = false, AllowRefresh = false, ExpiresUtc = DateTimeOffset.UtcNow.AddHours(2) });

            return RedirectToPage("/Index");
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or ArgumentException)
        {
            logger.LogError(ex, "Error durante el inicio de sesión.");
            Error = "No se ha podido contactar con el servicio de autenticación.";
            return Page();
        }
    }

    private static string? GetClaimValue(JsonElement payload, params string[] names)
    {
        foreach (var name in names)
            if (payload.TryGetProperty(name, out var value) &&
                value.ValueKind == JsonValueKind.String)
                return value.GetString();

        return null;
    }
}
