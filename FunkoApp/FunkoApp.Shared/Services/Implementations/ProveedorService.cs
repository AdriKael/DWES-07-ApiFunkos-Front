using System.Text.Json;
using FunkoApp.Shared.Dtos.Proveedores;
using FunkoApp.Shared.Mappers;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Repositories.Interfaces;
using FunkoApp.Shared.Services.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using MongoDB.Bson;

namespace FunkoApp.Shared.Services.Implementations;

public class ProveedorService(IProveedorRepository repo, IDistributedCache cache) : IProveedorService
{
    private const string Key = "catalogo:proveedores";

    private static readonly DistributedCacheEntryOptions Opt = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public async Task<IReadOnlyList<ProveedorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var json = await cache.GetStringAsync(Key, ct);
        if (json is not null)
        {
            var hit = JsonSerializer.Deserialize<List<ProveedorDto>>(json);
            if (hit is not null)
                return hit;
        }

        var data = (await repo.GetAllAsync(ct)).Select(x => x.ToDto()).ToList();
        await cache.SetStringAsync(Key, JsonSerializer.Serialize(data), Opt, ct);
        return data;
    }

    public async Task<ProveedorDto?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var oid))
            return null;
        var x = await repo.GetByIdAsync(oid, ct);
        return x?.ToDto();
    }

    public async Task<ProveedorDto?> CreateAsync(CrearProveedorDto dto, CancellationToken ct = default)
    {
        var n = dto.Nombre.Trim();
        if (await repo.ExistsAsync(n, ct: ct))
            return null;
        var x = await repo.AddAsync(
            new Proveedor { Nombre = n, Contacto = dto.Contacto.Trim(), Pais = dto.Pais.Trim() }, ct);
        await Invalidate(ct);
        return x.ToDto();
    }

    public async Task<ProveedorDto?>
        UpdateAsync(string id, ActualizarProveedorDto dto, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var oid))
            return null;
        var n = dto.Nombre.Trim();
        if (await repo.ExistsAsync(n, oid, ct))
            return null;
        var x = await repo.UpdateAsync(oid,
            new Proveedor { Id = oid, Nombre = n, Contacto = dto.Contacto.Trim(), Pais = dto.Pais.Trim() }, ct);
        if (x is not null)
            await Invalidate(ct);
        return x?.ToDto();
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
    {
        if (!ObjectId.TryParse(id, out var oid))
            return false;
        var ok = await repo.DeleteAsync(oid, ct);
        if (ok)
            await Invalidate(ct);
        return ok;
    }

    private async Task Invalidate(CancellationToken ct)
    {
        await cache.RemoveAsync(Key, ct);
    }
}