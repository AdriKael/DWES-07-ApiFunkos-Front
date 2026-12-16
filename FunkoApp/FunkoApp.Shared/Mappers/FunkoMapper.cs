using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Mappers;

<<<<<<< HEAD
/// <summary>
/// Mapeador de funkos: conversión entre la entidad del modelo de dominio y el DTO.
/// Centraliza el mapeo para que los servicios y las páginas no repitan
/// el mismo código de asignación de propiedades en cada acción.
/// Los métodos son de extensión: se escriben <c>funko.ToDto()</c> y se leen como el propio DTO.
/// </summary>
public static class FunkoMapper
{
    /// <summary>
    /// Convierte una entidad de funko en su DTO para la vista.
    /// </summary>
    /// <param name="funko">Funko (o null); un null se devuelve como null sin comprobaciones extra.</param>
    /// <returns>El funko convertido en DTO, o null si no hay funko.</returns>
    public static FunkoDto? ToDto(this Funko? funko) =>
        funko is null
            ? null
            : new FunkoDto(
                funko.Id,
                funko.Nombre,
                funko.Categoria,
                funko.Anio,
                funko.PrecioReferencia,
                funko.ImagenOrDefault(),
                funko.Activo,
                funko.EsNovedad)
            {
                Etiquetas = funko.Etiquetas.ToList(),
                Stock = funko.Stock
            };

    /// <summary>
    /// Convierte una colección de funkos en una lista de DTOs.
    /// </summary>
    /// <param name="funkos">Colección de funkos.</param>
    /// <returns>Lista de DTOs (vacía si la entrada es null).</returns>
    public static IReadOnlyList<FunkoDto> ToDtoList(this IEnumerable<Funko> funkos) =>
        funkos.Select(f => f.ToDto()!).ToList();

    /// <summary>
    /// Devuelve la imagen del funko o la de por defecto si no tiene.
    /// </summary>
    /// <param name="funko">Funko a consultar.</param>
    /// <returns>Ruta de imagen usable en la vista.</returns>
    private static string ImagenOrDefault(this Funko funko) =>
        string.IsNullOrWhiteSpace(funko.Imagen) ? "/images/funko-sin-imagen.svg" : funko.Imagen;
}
=======
public static class FunkoMapper
{
    public static FunkoDto? ToDto(this Funko? f)
    {
        return f is null
            ? null
            : new FunkoDto(f.Id, f.Nombre, f.CategoriaCatalogoId, f.CategoriaCatalogo?.Nombre ?? string.Empty,
                    f.ProveedorId, string.Empty, f.Anio, f.PrecioReferencia,
                    string.IsNullOrWhiteSpace(f.Imagen) ? "/images/funko-sin-imagen.svg" : f.Imagen, f.Activo,
                    f.EsNovedad)
            {
                Etiquetas = f.Etiquetas.ToList(),
                Stock = f.Stock
            };
    }

    public static IReadOnlyList<FunkoDto> ToDtoList(this IEnumerable<Funko> funkos)
    {
        return funkos.Select(x => x.ToDto()!).ToList();
    }
}
>>>>>>> dev
