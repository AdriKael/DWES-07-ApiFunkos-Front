using FunkoApp.Shared.Data;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace FunkoApp.Shared.Repositories.Implementations;

public class CategoriaRepository(AppDbContext db) : ICategoriaRepository
{
    public Task<List<CategoriaCatalogo>> GetAllAsync(CancellationToken ct = default) => db.Categorias.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(ct); public Task<CategoriaCatalogo?> GetByIdAsync(int id, CancellationToken ct = default) => db.Categorias.FirstOrDefaultAsync(x => x.Id == id, ct); public Task<bool> ExistsAsync(string n, int? exceptId = null, CancellationToken ct = default) => db.Categorias.AnyAsync(x => x.Nombre == n && (!exceptId.HasValue || x.Id != exceptId), ct); public Task<bool> IsUsedAsync(int id, CancellationToken ct = default) => db.Funkos.AnyAsync(x => x.CategoriaCatalogoId == id, ct); public async Task<CategoriaCatalogo> AddAsync(CategoriaCatalogo x, CancellationToken ct = default)
    {
        db.Categorias.Add(x);
        await db.SaveChangesAsync(ct);
        return x;
    }
    public async Task<CategoriaCatalogo?> UpdateAsync(int id, string n, CancellationToken ct = default)
    {
        var x = await db.Categorias.FindAsync([id], ct);
        if (x is null)
            return null;
        x.Nombre = n;
        await db.SaveChangesAsync(ct);
        return x;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var x = await db.Categorias.FindAsync([id], ct);
        if (x is null)
            return false;
        db.Categorias.Remove(x);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
