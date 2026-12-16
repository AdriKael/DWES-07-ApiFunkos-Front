using FunkoApp.Shared.Dtos.Categorias;
using FunkoApp.Shared.Models;
namespace FunkoApp.Shared.Mappers;

public static class CategoriaCatalogoMapper
{
    public static CategoriaDto ToDto(this CategoriaCatalogo x) => new(x.Id, x.Nombre);
}
