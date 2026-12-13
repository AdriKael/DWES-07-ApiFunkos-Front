using System.ComponentModel.DataAnnotations;
using FunkoApp.Shared.Models.Enums;

namespace FunkoApp.Shared.Models;

/// <summary>
/// Entidad de funko del catálogo.
/// El modelo se valida también en el formulario con DataAnnotations:
/// aquí solo quedan las restricciones de la base de datos.
/// Sus propiedades son las que pide el enunciado de la práctica: Id, Nombre, Categoria,
/// Anio, PrecioReferencia, Imagen (opcional), Etiquetas (opcional), Activo y EsNovedad.
/// </summary>
public class Funko
{
    /// <summary>Identificador único del funko (clave primaria).</summary>
    public long Id { get; set; }

    /// <summary>Nombre del funko (obligatorio, hasta 200 caracteres).</summary>
    [Required(ErrorMessage = "El nombre del funko es obligatorio")]
    [StringLength(200)]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Categoría del catálogo.</summary>
    public Categoria Categoria { get; set; }

    /// <summary>Año de la edición del funko (entre 2000 y 2030).</summary>
    [Range(2000, 2030, ErrorMessage = "El año debe estar entre 2000 y 2030")]
    public int Anio { get; set; }

    /// <summary>Precio de referencia en euros. La coma o el punto del formulario los normaliza el binder.</summary>
    [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0,01 y 100.000")]
    public decimal PrecioReferencia { get; set; }

    /// <summary>
    /// Ruta pública de la imagen subida, por ejemplo <c>/uploads/funkos/20261105101010_ab12cd34_foto.jpg</c>.
    /// Si está vacía, la vista usa la de por defecto.
    /// </summary>
    public string? Imagen { get; set; }

    /// <summary>
    /// Etiquetas libres del funko (oferta, recomendado...). Es una colección en memoria;
    /// con EF Core InMemory no hace falta la conversión a una sola columna de texto
    /// que el ejemplo define para SQLite.
    /// </summary>
    public List<string> Etiquetas { get; set; } = [];

    /// <summary>Si el funko sigue en el catálogo. La baja lógica lo pone a false.</summary>
    public bool Activo { get; set; } = true;

    /// <summary>Unidades disponibles en el inventario.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
    public int Stock { get; set; } = 10;

    /// <summary>Si el funko entra en el escaparate de novedades.</summary>
    public bool EsNovedad { get; set; }
}
