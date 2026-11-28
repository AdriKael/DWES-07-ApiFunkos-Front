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