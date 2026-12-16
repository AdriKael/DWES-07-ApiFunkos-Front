using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Repositories.Interfaces;

public interface ICategoriaRepository
{
    Task<List<CategoriaCatalogo>> GetAllAsync(CancellationToken ct = default);
    Task<CategoriaCatalogo?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(string nombre, int? exceptId = null, CancellationToken ct = default);
    Task<bool> IsUsedAsync(int id, CancellationToken ct = default);
    Task<CategoriaCatalogo> AddAsync(CategoriaCatalogo x, CancellationToken ct = default);
    Task<CategoriaCatalogo?> UpdateAsync(int id, string nombre, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}