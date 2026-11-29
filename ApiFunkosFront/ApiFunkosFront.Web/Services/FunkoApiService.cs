using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ApiFunkosFront.Web.Services;

/// <summary>Acceso HTTP a los endpoints públicos del catálogo.</summary>
public sealed class FunkoApiService(IHttpClientFactory factory, IConfiguration configuration) {
    private readonly HttpClient _http = factory.CreateClient("ApiFunkos");

    public string PublicBaseUrl =>
        (configuration["Api:PublicBaseUrl"] ?? "http://localhost:5087").TrimEnd('/');

    public async Task<PagedResult<FunkoDto>> GetFunkosAsync(
        string? nombre, int pagina, string? categoriaId, CancellationToken ct = default) {
        var query = new List<string> {
            $"pagina={pagina}",
            "tamanoPagina=12"
        };
        if (!string.IsNullOrWhiteSpace(nombre))
            query.Add($"nombre={Uri.EscapeDataString(nombre.Trim())}");

        // El endpoint actual filtra por nombre; el filtro de categoría se aplica en el cliente
        // sobre la página solicitada hasta que la API exponga categoriaId como parámetro.
        using var response = await _http.GetAsync($"api/funkos?{string.Join("&", query)}", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PagedResult<FunkoDto>>(ct);
        result ??= new PagedResult<FunkoDto>();

        if (!string.IsNullOrWhiteSpace(categoriaId))
            result.Datos = result.Datos.Where(x => x.CategoriaId == categoriaId).ToList();

        return result;
    }

    public async Task<List<FunkoDto>> GetAllFunkosAsync(string? nombre, CancellationToken ct = default) {
        var primeraPagina = await GetFunkosAsync(nombre, 1, null, ct);
        var funkos = new List<FunkoDto>(primeraPagina.Datos);

        for (var pagina = 2; pagina <= primeraPagina.TotalPaginas; pagina++) {
            var resultado = await GetFunkosAsync(nombre, pagina, null, ct);
            funkos.AddRange(resultado.Datos);
        }

        return funkos;
    }

    public async Task<List<CategoriaDto>> GetCategoriasAsync(CancellationToken ct = default) {
        using var response = await _http.GetAsync("api/categorias?pagina=1&tamanoPagina=100", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PagedResult<CategoriaDto>>(ct);
        return result?.Datos ?? [];
    }

    public async Task<List<ProveedorDto>> GetProveedoresAsync(CancellationToken ct = default) {
        using var response = await _http.GetAsync("api/proveedores?pagina=1&tamanoPagina=100", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<PagedResult<ProveedorDto>>(ct);
        return result?.Datos ?? [];
    }


    public async Task<FunkoDto?> GetFunkoByIdAsync(int id, CancellationToken ct = default) {
        using var response = await _http.GetAsync($"api/funkos/{id}", ct);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<FunkoDto>(ct);
    }

    public async Task<string?> CreateFunkoAsync(
        string nombre, string categoriaId, string proveedorId, int stock, decimal precio,
        IFormFile? archivo, string token, CancellationToken ct = default) {
        using var request = new HttpRequestMessage(HttpMethod.Post,
            archivo is null ? "api/funkos" : "api/funkos/imagen");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        if (archivo is null) {
            request.Content = JsonContent.Create(new {
                Nombre = nombre, CategoriaId = categoriaId, ProveedorId = proveedorId,
                Stock = stock, Precio = precio
            });
        }
        else {
            var form = new MultipartFormDataContent();
            form.Add(new StringContent(nombre), "Nombre");
            form.Add(new StringContent(categoriaId), "CategoriaId");
            form.Add(new StringContent(proveedorId), "ProveedorId");
            form.Add(new StringContent(stock.ToString(CultureInfo.InvariantCulture)), "Stock");
            form.Add(new StringContent(precio.ToString(CultureInfo.InvariantCulture)), "Precio");
            var fileContent = new StreamContent(archivo.OpenReadStream());
            if (!string.IsNullOrWhiteSpace(archivo.ContentType))
                fileContent.Headers.ContentType =
                    MediaTypeHeaderValue.Parse(archivo.ContentType);
            form.Add(fileContent, "archivo", Path.GetFileName(archivo.FileName));
            request.Content = form;
        }

        using var response = await _http.SendAsync(request, ct);
        return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response, ct);
    }

    public async Task<string?> UpdateFunkoAsync(
        int id, string nombre, string categoriaId, string proveedorId, int stock, decimal precio,
        string? imagenActual, IFormFile? archivo, string token, CancellationToken ct = default) {
        using var request = new HttpRequestMessage(HttpMethod.Put, $"api/funkos/{id}");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        request.Content = JsonContent.Create(new {
            Nombre = nombre, CategoriaId = categoriaId, ProveedorId = proveedorId,
            Stock = stock, Precio = precio, Imagen = imagenActual
        });

        using var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return await ReadErrorAsync(response, ct);

        if (archivo is null) return null;

        using var imageRequest = new HttpRequestMessage(HttpMethod.Patch, $"api/funkos/{id}/imagen");
        imageRequest.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        var form = new MultipartFormDataContent();
        var fileContent = new StreamContent(archivo.OpenReadStream());
        if (!string.IsNullOrWhiteSpace(archivo.ContentType))
            fileContent.Headers.ContentType =
                MediaTypeHeaderValue.Parse(archivo.ContentType);
        form.Add(fileContent, "archivo", Path.GetFileName(archivo.FileName));
        imageRequest.Content = form;

        using var imageResponse = await _http.SendAsync(imageRequest, ct);
        return imageResponse.IsSuccessStatusCode ? null : await ReadErrorAsync(imageResponse, ct);
    }

    public async Task<string?> DeleteFunkoAsync(int id, string token, CancellationToken ct = default) {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/funkos/{id}");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
        using var response = await _http.SendAsync(request, ct);
        return response.IsSuccessStatusCode ? null : await ReadErrorAsync(response, ct);
    }

    public async Task<string?> DeleteFunkoImageAsync(
        int id,
        string token,
        CancellationToken ct = default) {
        using var request = new HttpRequestMessage(
            HttpMethod.Delete,
            $"api/funkos/{id}/imagen");

        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        using var response = await _http.SendAsync(request, ct);

        return response.IsSuccessStatusCode
            ? null
            : await ReadErrorAsync(response, ct);
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response, CancellationToken ct) {
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(body))
            try {
                using var json = JsonDocument.Parse(body);
                if (json.RootElement.TryGetProperty("detail", out var detail) &&
                    detail.ValueKind == JsonValueKind.String)
                    return detail.GetString()!;
                if (json.RootElement.TryGetProperty("title", out var title) &&
                    title.ValueKind == JsonValueKind.String)
                    return title.GetString()!;
                if (json.RootElement.TryGetProperty("errors", out var errors))
                    return string.Join(" ", errors.EnumerateObject()
                        .SelectMany(x => x.Value.EnumerateArray())
                        .Select(x => x.GetString()));
            }
            catch (JsonException) {
            }

        return $"La API ha devuelto el estado {(int)response.StatusCode} ({response.ReasonPhrase}).";
    }

    public string GetImageUrl(string? path) {
        // Si no hay imagen, utilizamos la imagen predeterminada.
        if (string.IsNullOrWhiteSpace(path))
            path = configuration["Api:DefaultImagePath"]
                   ?? "/uploads/funkos/funko-default.jpg";

        // Normalizamos las barras.
        path = path.Replace('\\', '/');

        // Si recibimos una URL completa, conservamos su dirección.
        if (Uri.TryCreate(path, UriKind.Absolute, out var absolute)
            && (absolute.Scheme == Uri.UriSchemeHttp ||
                absolute.Scheme == Uri.UriSchemeHttps))
            return absolute.ToString();

        // Convertimos las rutas antiguas a las nuevas.
        if (path.Contains("imagenes/funkos/", StringComparison.OrdinalIgnoreCase)) {
            var nombreArchivo = Path.GetFileNameWithoutExtension(path);

            path = $"/uploads/funkos/{nombreArchivo}.jpg";
        }

        return $"{PublicBaseUrl}/{path.TrimStart('/')}";
    }
}