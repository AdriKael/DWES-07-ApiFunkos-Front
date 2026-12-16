using FunkoApp.Shared.Models;
using MongoDB.Bson;

namespace FunkoApp.Shared.Repositories.Interfaces;

public interface IProveedorRepository
{
    Task<List<Proveedor>> GetAllAsync(CancellationToken ct = default);
    Task<Proveedor> GetByIdAsync(ObjectId id, CancellationToken ct = default);
    Task<bool> ExistsAsync(string nombre, ObjectId? exceptId = null, CancellationToken ct = default);
    Task<Proveedor> AddAsync(Proveedor proveedor, CancellationToken ct = default);
    Task<Proveedor?> UpdateAsync(ObjectId id, Proveedor proveedor, CancellationToken ct = default);
    Task<bool> DeleteAsync(ObjectId id, CancellationToken ct = default);
}