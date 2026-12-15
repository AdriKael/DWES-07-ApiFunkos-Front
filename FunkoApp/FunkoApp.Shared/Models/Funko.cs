using System.ComponentModel.DataAnnotations;

namespace FunkoApp.Shared.Models;

/// <summary>Entidad de Funko. La categoría se relaciona con PostgreSQL/EF y el proveedor con MongoDB.</summary>
public class Funko
{
    public long Id
    {
        get; set;
    }
    [Required, StringLength(200)] public string Nombre { get; set; } = string.Empty;
    [Required]
    public int CategoriaCatalogoId
    {
        get; set;
    }
    public CategoriaCatalogo? CategoriaCatalogo
    {
        get; set;
    }
    /// <summary>ObjectId del proveedor almacenado en MongoDB, serializado como texto.</summary>
    [Required, StringLength(24, MinimumLength = 24)] public string ProveedorId { get; set; } = string.Empty;
    [Range(2000, 2030)]
    public int Anio
    {
        get; set;
    }
    [Range(0.01, 100000)]
    public decimal PrecioReferencia
    {
        get; set;
    }
    public string? Imagen
    {
        get; set;
    }
    public List<string> Etiquetas { get; set; } = [];
    public bool Activo { get; set; } = true;
    [Range(0, int.MaxValue)] public int Stock { get; set; } = 10;
    public bool EsNovedad
    {
        get; set;
    }
}
