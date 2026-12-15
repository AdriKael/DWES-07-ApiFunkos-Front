using System.Text.Json;
using FunkoApp.Shared.Dtos.Categorias;
using FunkoApp.Shared.Mappers;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Repositories.Interfaces;
using FunkoApp.Shared.Services.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace FunkoApp.Shared.Services.Implementations;

public class CategoriaService(ICategoriaRepository repo, IDistributedCache cache) : ICategoriaService
{
    private const string Key = "catalogo:categorias";

    private static readonly DistributedCacheEntryOptions Opt = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public async Task<IReadOnlyList<CategoriaDto>> GetAllAsync(CancellationToken ct = default)
    {
        var json = await cache.GetStringAsync(Key, ct);
        if (json != null)
        {
            var hit = JsonSerializer.Deserialize<List<CategoriaDto>>(json);
            if (hit != null)
                return hit;
        }

        var data = (await repo.GetAllAsync(ct)).Select(x => x.ToDto()).ToList();
        await cache.SetStringAsync(Key, JsonSerializer.Serialize(data), Opt, ct);
        return data;
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return (await repo.GetByIdAsync(id, ct))?.ToDto();
    }

    public async Task<CategoriaDto?> CreateAsync(CrearCategoriaDto dto, CancellationToken ct = default)
    {
        var n = dto.Nombre.Trim();
        if (await repo.ExistsAsync(n, ct: ct))
            return null;
        var x = await repo.AddAsync(new CategoriaCatalogo { Nombre = n }, ct);
        await Invalidate(ct);
        return x.ToDto();
    }

    public async Task<CategoriaDto?> UpdateAsync(int id, ActualizarCategoriaDto dto, CancellationToken ct = default)
    {
        var n = dto.Nombre.Trim();
        if (await repo.ExistsAsync(n, id, ct))
            return null;
        var x = await repo.UpdateAsync(id, n, ct);
        if (x != null)
            await Invalidate(ct);
        return x?.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (await repo.IsUsedAsync(id, ct))
            return false;
        var ok = await repo.DeleteAsync(id, ct);
        if (ok)
            await Invalidate(ct);
        return ok;
    }

    private async Task Invalidate(CancellationToken ct)
    {
        await cache.RemoveAsync(Key, ct);
    }
}