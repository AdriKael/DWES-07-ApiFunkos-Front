namespace ApiFunkosFront.Web.Services;

public sealed class PagedResult<T>
{
    public List<T> Datos { get; set; } = [];
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int TamanoPagina { get; set; }
    public int TotalPaginas { get; set; }
}

public sealed class FunkoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string CategoriaId { get; set; } = "";
    public string ProveedorId { get; set; } = "";
    public int Stock { get; set; }
    public decimal Precio { get; set; }
    public string? Imagen { get; set; }
}

public sealed class CategoriaDto
{
    public string Id { get; set; } = "";
    public string Nombre { get; set; } = "";
}

public sealed class ProveedorDto
{
    public string Id { get; set; } = "";
    public string Nombre { get; set; } = "";
}
