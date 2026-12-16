using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Repositories.Interfaces;

public interface IFunkoRepository
{
    Task<IReadOnlyList<Funko>> GetAllAsync(CancellationToken ct = default);
    Task<Funko?> GetByIdAsync(long id, CancellationToken ct = default);
    Task<bool> ExistsNameAsync(string name, long? exceptId = null, CancellationToken ct = default);
    Task<Funko?> AddAsync(Funko entity, CancellationToken ct = default);
    Task<Funko?> UpdateAsync(long id, Funko entity, CancellationToken ct = default);
    Task<bool> SetActiveAsync(long id, bool active, CancellationToken ct = default);
    Task<bool> BuyAsync(IReadOnlyCollection<LineaCarrito> lines, CancellationToken ct = default);
}