using System.Text.Json;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Mappers;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Repositories.Interfaces;
using FunkoApp.Shared.Services.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace FunkoApp.Shared.Services.Implementations;

public class FunkoService(IFunkoRepository repository, IDistributedCache cache, ILogger<FunkoService> logger)
    : IFunkoService
{
    private const string Key = "catalogo:funkos";

    private static readonly DistributedCacheEntryOptions Opt = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public async Task<IReadOnlyList<FunkoDto>> GetAllAsync(CancellationToken ct = default)
    {
        var json = await cache.GetStringAsync(Key, ct);
        if (json != null)
        {
            var hit = JsonSerializer.Deserialize<List<FunkoDto>>(json);
            if (hit != null)
                return hit;
        }

        var data = (await repository.GetAllAsync(ct)).Select(x => x.ToDto()).ToList();
        await cache.SetStringAsync(Key, JsonSerializer.Serialize(data), Opt, ct);
        return data!;
    }

    public async Task<FunkoDto?> GetByIdAsync(long id, CancellationToken ct = default)
    {
        var key = $"catalogo:funko:{id}";
        var json = await cache.GetStringAsync(key, ct);
        if (json != null)
        {
            var hit = JsonSerializer.Deserialize<FunkoDto>(json);
            if (hit != null)
                return hit;
        }

        var x = await repository.GetByIdAsync(id, ct);
        if (x == null)
            return null;
        var dto = x.ToDto();
        await cache.SetStringAsync(key, JsonSerializer.Serialize(dto), Opt, ct);
        return dto;
    }

    public async Task<FunkoDto?> CreateAsync(Funko funko, CancellationToken ct = default)
    {
        if (await repository.ExistsNameAsync(funko.Nombre, ct: ct))
        {
            logger.LogWarning("Funko duplicado: {Nombre}", funko.Nombre);
            return null;
        }

        var x = await repository.AddAsync(funko, ct);
        if (x == null)
            return null;
        await Invalidate(ct);
        return x.ToDto();
    }

    public async Task<FunkoDto?> UpdateAsync(long id, Funko funko, CancellationToken ct = default)
    {
        if (await repository.ExistsNameAsync(funko.Nombre, id, ct))
            return null;
        var x = await repository.UpdateAsync(id, funko, ct);
        if (x != null)
        {
            await Invalidate(ct);
            await InvalidateOne(id, ct);
        }

        return x?.ToDto();
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
    {
        var ok = await repository.SetActiveAsync(id, false, ct);
        if (ok)
        {
            await Invalidate(ct);
            await InvalidateOne(id, ct);
        }

        return ok;
    }

    public async Task<bool> RestoreAsync(long id, CancellationToken ct = default)
    {
        var ok = await repository.SetActiveAsync(id, true, ct);
        if (ok)
        {
            await Invalidate(ct);
            await InvalidateOne(id, ct);
        }

        return ok;
    }

    public async Task<bool> ComprarAsync(IReadOnlyCollection<LineaCarrito> lines, CancellationToken ct = default)
    {
        var ok = await repository.BuyAsync(lines, ct);
        if (ok)
        {
            await Invalidate(ct);
            foreach (var line in lines)
                await InvalidateOne(line.FunkoId, ct);
        }

        return ok;
    }

    private async Task Invalidate(CancellationToken ct)
    {
        await cache.RemoveAsync(Key, ct);
    }

    private async Task InvalidateOne(long id, CancellationToken ct)
    {
        await cache.RemoveAsync($"catalogo:funko:{id}", ct);
    }
}