using FunkoApp.Shared.Data;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Repositories.Implementations;

public class FunkoRepository(AppDbContext db) : IFunkoRepository
{
    public async Task<IReadOnlyList<Funko>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Funkos.AsNoTracking().Include(x => x.CategoriaCatalogo).OrderBy(x => x.Nombre).ToListAsync(ct);
    }

    public Task<Funko?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        return db.Funkos.AsNoTracking().Include(x => x.CategoriaCatalogo).FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public Task<bool> ExistsNameAsync(string name, long? exceptId = null, CancellationToken ct = default)
    {
        return db.Funkos.AnyAsync(x => x.Nombre == name && (!exceptId.HasValue || x.Id != exceptId.Value), ct);
    }

    public async Task<Funko?> AddAsync(Funko entity, CancellationToken ct = default)
    {
        db.Funkos.Add(entity);
        try
        {
            await db.SaveChangesAsync(ct);
            return entity;
        }
        catch (DbUpdateException)
        {
            db.Entry(entity).State = EntityState.Detached;
            return null;
        }
    }

    public async Task<Funko?> UpdateAsync(long id, Funko entity, CancellationToken ct = default)
    {
        var current = await db.Funkos.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (current is null)
            return null;
        current.Nombre = entity.Nombre;
        current.Anio = entity.Anio;
        current.PrecioReferencia = entity.PrecioReferencia;
        current.Imagen = entity.Imagen;
        current.Etiquetas = entity.Etiquetas.ToList();
        current.EsNovedad = entity.EsNovedad;
        current.Stock = entity.Stock;
        current.CategoriaCatalogoId = entity.CategoriaCatalogoId;
        current.ProveedorId = entity.ProveedorId;
        try
        {
            await db.SaveChangesAsync(ct);
            return current;
        }
        catch (DbUpdateException)
        {
            return null;
        }
    }

    public async Task<bool> SetActiveAsync(long id, bool active, CancellationToken ct = default)
    {
        var x = await db.Funkos.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (x is null)
            return false;
        x.Activo = active;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> BuyAsync(IReadOnlyCollection<LineaCarrito> lines, CancellationToken ct = default)
    {
        if (lines.Count == 0 || lines.Any(x => x.Cantidad <= 0))
            return false;
        var ids = lines.Select(x => x.FunkoId).Distinct().ToList();
        var items = await db.Funkos.Where(x => ids.Contains(x.Id) && x.Activo).ToListAsync(ct);
        if (items.Count != ids.Count ||
            lines.Any(l => items.First(x => x.Id == l.FunkoId).Stock < l.Cantidad))
            return false;
        foreach (var l in lines)
            items.First(x => x.Id == l.FunkoId).Stock -= l.Cantidad;
        await db.SaveChangesAsync(ct);
        return true;
    }
}