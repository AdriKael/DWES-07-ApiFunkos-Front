using FunkoApp.Shared.Dtos.Proveedores;
using FunkoApp.Shared.Models;
namespace FunkoApp.Shared.Mappers;

public static class ProveedorMapper
{
    public static ProveedorDto ToDto(this Proveedor x) => new(x.Id.ToString(), x.Nombre, x.Contacto, x.Pais);
}
