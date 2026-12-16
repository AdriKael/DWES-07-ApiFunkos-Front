using FunkoApp.Shared.Dtos.Proveedores;

namespace FunkoApp.Shared.Services.Interfaces;

public interface IProveedorService
{
    Task<IReadOnlyList<ProveedorDto>> GetAllAsync(CancellationToken ct = default);
    Task<ProveedorDto?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<ProveedorDto?> CreateAsync(CrearProveedorDto dto, CancellationToken ct = default);
    Task<ProveedorDto?> UpdateAsync(string id, ActualizarProveedorDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}