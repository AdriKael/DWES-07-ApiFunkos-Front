namespace FunkoApp.Shared.Dtos;

/// <summary>Datos de presentación de un Funko, enriquecidos con los nombres de categoría y proveedor.</summary>
public record FunkoDto(
    long Id,
    string Nombre,
    int CategoriaId,
    string CategoriaNombre,
    string ProveedorId,
    string ProveedorNombre,
    int Anio,
    decimal PrecioReferencia,
    string Imagen,
    bool Activo,
    bool EsNovedad)
{
    public IReadOnlyList<string> Etiquetas { get; init; } = [];
    public int Stock { get; init; } = 10;
    public decimal PrecioFinal => decimal.Round(PrecioReferencia * 1.21m, 2, MidpointRounding.AwayFromZero);
}