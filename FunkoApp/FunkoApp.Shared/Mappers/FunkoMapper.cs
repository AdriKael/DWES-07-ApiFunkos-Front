using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Mappers;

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