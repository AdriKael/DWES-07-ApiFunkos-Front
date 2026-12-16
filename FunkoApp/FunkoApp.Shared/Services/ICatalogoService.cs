using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Dtos.Categorias;
using FunkoApp.Shared.Dtos.Proveedores;
using FunkoApp.Shared.Models;
namespace FunkoApp.Shared.Services;

public interface ICatalogoService
{
    Task<IReadOnlyList<FunkoDto>> GetAllFunkosAsync(CancellationToken ct = default);
    Task<FunkoDto?> GetFunkoByIdAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<CategoriaDto>> GetAllCategoriasAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProveedorDto>> GetAllProveedoresAsync(CancellationToken ct = default);
    Task<CategoriaDto?> GetCategoriaByIdAsync(int id, CancellationToken ct = default);
    Task<CategoriaDto?> CreateCategoriaAsync(CrearCategoriaDto dto, CancellationToken ct = default);
    Task<CategoriaDto?> UpdateCategoriaAsync(int id, ActualizarCategoriaDto dto, CancellationToken ct = default);
    Task<bool> DeleteCategoriaAsync(int id, CancellationToken ct = default);
    Task<ProveedorDto?> GetProveedorByIdAsync(string id, CancellationToken ct = default);
    Task<ProveedorDto?> CreateProveedorAsync(CrearProveedorDto dto, CancellationToken ct = default);
    Task<ProveedorDto?> UpdateProveedorAsync(string id, ActualizarProveedorDto dto, CancellationToken ct = default);
    Task<bool> DeleteProveedorAsync(string id, CancellationToken ct = default);
    Task<FunkoDto?> CreateFunkoAsync(Funko funko, CancellationToken ct = default);
    Task<FunkoDto?> UpdateFunkoAsync(long id, Funko funko, CancellationToken ct = default);
    Task<bool> DeleteFunkoAsync(long id, CancellationToken ct = default);
    Task<bool> RestoreFunkoAsync(long id, CancellationToken ct = default);
    Task<bool> ComprarAsync(IReadOnlyCollection<LineaCarrito> lineas, CancellationToken ct = default);
}
