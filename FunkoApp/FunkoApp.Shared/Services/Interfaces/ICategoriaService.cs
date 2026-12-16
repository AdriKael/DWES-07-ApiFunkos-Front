using FunkoApp.Shared.Dtos.Categorias;

namespace FunkoApp.Shared.Services.Interfaces;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoriaDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CategoriaDto?> CreateAsync(CrearCategoriaDto dto, CancellationToken ct = default);
    Task<CategoriaDto?> UpdateAsync(int id, ActualizarCategoriaDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}