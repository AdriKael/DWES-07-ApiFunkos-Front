<<<<<<< HEAD
using FunkoApp.Shared.Models.Enums;

namespace FunkoApp.Shared.Dtos;

/// <summary>
/// Representación pública de un funko para las vistas.
/// Envuelve la entidad sin exponer el modelo de la base de datos:
/// las vistas solo conocen este tipo y el modelo siguen siendo intercambiables.
/// </summary>
/// <param name="Id">Identificador del funko.</param>
/// <param name="Nombre">Nombre visible.</param>
/// <param name="Categoria">Categoría (el enum, para que la vista pueda hacer switch).</param>
/// <param name="Anio">Año de la edición del funko.</param>
/// <param name="PrecioReferencia">Precio de referencia en euros.</param>
/// <param name="Imagen">Ruta de la imagen, ya resuelta con la de por defecto.</param>
/// <param name="Activo">Si el funko sigue en el catálogo.</param>
/// <param name="EsNovedad">Si el funko entra en el escaparate de novedades.</param>
public record FunkoDto(
    long Id,
    string Nombre,
    Categoria Categoria,
=======
namespace FunkoApp.Shared.Dtos;

/// <summary>Datos de presentación de un Funko, enriquecidos con los nombres de categoría y proveedor.</summary>
public record FunkoDto(
    long Id,
    string Nombre,
    int CategoriaId,
    string CategoriaNombre,
    string ProveedorId,
    string ProveedorNombre,
>>>>>>> dev
    int Anio,
    decimal PrecioReferencia,
    string Imagen,
    bool Activo,
    bool EsNovedad)
{
<<<<<<< HEAD
    /// <summary>
    /// Etiquetas libres del funko. Va como propiedad y no como parámetro posicional
    /// para no romper las construcciones que no tienen etiquetas.
    /// </summary>
    public IReadOnlyList<string> Etiquetas { get; init; } = [];

    /// <summary>Unidades disponibles en el inventario.</summary>
    public int Stock { get; init; } = 10;

    /// <summary>Precio final mostrado al comprador, con IVA general del 21 % y redondeo a céntimos.</summary>
    public decimal PrecioFinal => decimal.Round(PrecioReferencia * 1.21m, 2, MidpointRounding.AwayFromZero);
}
=======
    public IReadOnlyList<string> Etiquetas { get; init; } = [];
    public int Stock { get; init; } = 10;
    public decimal PrecioFinal => decimal.Round(PrecioReferencia * 1.21m, 2, MidpointRounding.AwayFromZero);
}
>>>>>>> dev
