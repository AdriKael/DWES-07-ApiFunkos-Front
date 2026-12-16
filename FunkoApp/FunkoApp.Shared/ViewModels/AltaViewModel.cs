using System.ComponentModel.DataAnnotations;
using FunkoApp.Shared.Dtos;
<<<<<<< HEAD
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Models.Enums;
using Microsoft.AspNetCore.Http;

namespace FunkoApp.Shared.ViewModels;

/// <summary>
/// ViewModel del formulario de alta y edición de un funko: los datos del formulario
/// y solo ellos. Es una clase con propiedades y comportamiento (POO de verdad): además
/// de enlazar con el formulario —el objeto completo, con su prefijo de enlazado—, sabe
/// convertirse en la entidad que se guarda. Las dos visiones usan este mismo ViewModel,
/// como el ejemplo usa su <c>ProductFormViewModel</c> compartido.
/// </summary>
public class AltaViewModel
{
    /// <summary>Identificador del funko (0 en el alta; lo usa la edición).</summary>
    public long Id { get; set; }

    /// <summary>Nombre del funko.</summary>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 200 caracteres.")]
    public string Nombre { get; set; } = "";

    /// <summary>Categoría del catálogo; obligatoria, así que el formulario empieza sin elegir.</summary>
    [Required(ErrorMessage = "Selecciona una categoría.")]
    public Categoria? Categoria { get; set; }

    /// <summary>Año de la edición del funko.</summary>
    [Range(2000, 2030, ErrorMessage = "El año debe estar entre 2000 y 2030.")]
    public int Anio { get; set; }

    /// <summary>Precio de referencia en euros (el binder lo lee con cultura invariable).</summary>
    [Range(0.01, 100000, ErrorMessage = "El precio debe estar entre 0,01 y 100.000.")]
    public decimal PrecioReferencia { get; set; }

    /// <summary>Etiquetas marcadas en las casillas del formulario.</summary>
    public List<string> Etiquetas { get; set; } = [];

    /// <summary>Si el funko entra en el escaparate de novedades.</summary>
    public bool EsNovedad { get; set; }

    /// <summary>
    /// Imagen actual del funko (la ruta pública guardada). Se conserva en la edición
    /// cuando no se sube ninguna nueva.
    /// </summary>
    public string? Imagen { get; set; }

    /// <summary>
    /// Imagen subida en el formulario (opcional). La guarda el servicio de almacenamiento:
    /// el ViewModel solo transporta el fichero, no decide su nombre ni dónde vive.
    /// </summary>
    public IFormFile? ImagenFile { get; set; }

    /// <summary>Categorías disponibles en el desplegable del formulario.</summary>
    public IReadOnlyList<Categoria> Categorias { get; } = Enum.GetValues<Categoria>();

    /// <summary>Etiquetas disponibles en las casillas del formulario.</summary>
    public IReadOnlyList<string> EtiquetasDisponibles { get; } = ["oferta", "novedad", "recomendado", "top ventas", "clásico"];

    /// <summary>Si el formulario está editando un funko en vez de dando de alta.</summary>
    public bool EsEdicion => Id > 0;

    /// <summary>Título del formulario.</summary>
    public string Titulo => EsEdicion ? "Editar Funko" : "Añadir un Funko";

    /// <summary>
    /// Precarga el formulario con los datos de un funko que ya existe (edición).
    /// El mapeo vive en el ViewModel compartido para que las dos visiones lo hagan
    /// exactamente igual, como el ejemplo guarda su <c>ToFormViewModel</c>.
    /// </summary>
    /// <param name="funko">DTO que devuelve el servicio del catálogo.</param>
    /// <returns>El propio formulario, listo para la vista de edición.</returns>
    public AltaViewModel ToFormViewModel(FunkoDto funko)
    {
        Id = funko.Id;
        Nombre = funko.Nombre;
        Categoria = funko.Categoria;
        Anio = funko.Anio;
        PrecioReferencia = funko.PrecioReferencia;
        Etiquetas = funko.Etiquetas.ToList();
        EsNovedad = funko.EsNovedad;
        Imagen = funko.Imagen;
        return this;
    }

    /// <summary>
    /// Convierte el formulario en la entidad que se guarda en el catálogo.
    /// Los textos se reciben con <c>?? string.Empty</c> porque el binder devuelve null en
    /// los campos vacíos y este método puede llamarse antes de comprobar el ModelState:
    /// aquí no se puede permitir un nulo. Los textos se recortan aquí y no en la vista.
    /// La imagen vacía vuelve a null: el campo oculto del formulario manda la ruta actual
    /// y, si no se sube ninguna nueva, esa ruta es la que se conserva.
    /// </summary>
    /// <returns>La entidad Funko lista para guardar.</returns>
    public Funko ToEntity() => new()
    {
        Nombre = (Nombre ?? string.Empty).Trim(),
        Categoria = Categoria!.Value,
        Anio = Anio,
        PrecioReferencia = PrecioReferencia,
        Etiquetas = Etiquetas.ToList(),
        EsNovedad = EsNovedad,
        Imagen = string.IsNullOrWhiteSpace(Imagen) ? null : Imagen.Trim()
    };
=======
using FunkoApp.Shared.Dtos.Categorias;
using FunkoApp.Shared.Dtos.Proveedores;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Http;
namespace FunkoApp.Shared.ViewModels;

public class AltaViewModel
{
    public long Id
    {
        get; set;
    }
    [Required, StringLength(200, MinimumLength = 2)] public string Nombre { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
    public int CategoriaCatalogoId
    {
        get; set;
    }
    [Required(ErrorMessage = "Selecciona un proveedor."), RegularExpression("^[a-fA-F0-9]{24}$", ErrorMessage = "El proveedor seleccionado no es válido.")] public string ProveedorId { get; set; } = string.Empty;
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
    public List<string> Etiquetas { get; set; } = [];
    public bool EsNovedad
    {
        get; set;
    }
    public string? Imagen
    {
        get; set;
    }
    public IFormFile? ImagenFile
    {
        get; set;
    }
    public IReadOnlyList<CategoriaDto> Categorias { get; set; } = [];
    public IReadOnlyList<ProveedorDto> Proveedores { get; set; } = [];
    public IReadOnlyList<string> EtiquetasDisponibles { get; } = ["oferta", "novedad", "recomendado", "top ventas", "clásico"];
    public bool EsEdicion => Id > 0;
    public string Titulo => EsEdicion ? "Editar Funko" : "Añadir un Funko";
    public AltaViewModel ToFormViewModel(FunkoDto f)
    {
        Id = f.Id;
        Nombre = f.Nombre;
        CategoriaCatalogoId = f.CategoriaId;
        ProveedorId = f.ProveedorId;
        Anio = f.Anio;
        PrecioReferencia = f.PrecioReferencia;
        Etiquetas = f.Etiquetas.ToList();
        EsNovedad = f.EsNovedad;
        Imagen = f.Imagen;
        return this;
    }
    public Funko ToEntity() => new() { Nombre = (Nombre ?? string.Empty).Trim(), CategoriaCatalogoId = CategoriaCatalogoId, ProveedorId = (ProveedorId ?? string.Empty).Trim(), Anio = Anio, PrecioReferencia = PrecioReferencia, Etiquetas = Etiquetas.ToList(), EsNovedad = EsNovedad, Imagen = string.IsNullOrWhiteSpace(Imagen) ? null : Imagen.Trim() };
>>>>>>> dev
}
