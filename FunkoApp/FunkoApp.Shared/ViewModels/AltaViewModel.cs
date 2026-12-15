using System.ComponentModel.DataAnnotations;
using FunkoApp.Shared.Dtos;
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
}
