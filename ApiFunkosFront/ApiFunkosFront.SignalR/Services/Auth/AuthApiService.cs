using System.Net.Http.Json;
using ApiFunkosFront.SignalR.Models.Auth;

namespace ApiFunkosFront.SignalR.Services.Auth;

/// <summary>
/// Cliente HTTP del endpoint de autenticación de ApiFunkos.
/// </summary>
public sealed class AuthApiService(IHttpClientFactory httpClientFactory) {
    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default) {
        var client = httpClientFactory.CreateClient("ApiFunkos");

        using var response = await client.PostAsJsonAsync(
            "api/auth/login",
            new {
                username = request.Username,
                password = request.Password
            },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<LoginResponse>(
            cancellationToken: cancellationToken);
    }
}
