using System.Text.Json;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Dtos.Categorias;
using FunkoApp.Shared.Dtos.Proveedores;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Services.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace FunkoApp.Shared.Services;

/// <summary>Fachada del catálogo; cachea DTO enriquecidos con categoría y proveedor.</summary>
public class CatalogoService(
    IFunkoService funkos,
    ICategoriaService categorias,
    IProveedorService proveedores,
    IDistributedCache cache) : ICatalogoService
{
    private const string CatalogoKey = "catalogo:completo:funkos:v1";

    private static readonly DistributedCacheEntryOptions CacheOptions = new()
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    };

    public Task<IReadOnlyList<CategoriaDto>> GetAllCategoriasAsync(CancellationToken ct = default)
    {
        return categorias.GetAllAsync(ct);
    }

    public Task<IReadOnlyList<ProveedorDto>> GetAllProveedoresAsync(CancellationToken ct = default)
    {
        return proveedores.GetAllAsync(ct);
    }

    public Task<CategoriaDto?> GetCategoriaByIdAsync(int id, CancellationToken ct = default)
    {
        return categorias.GetByIdAsync(id, ct);
    }

    public async Task<CategoriaDto?> CreateCategoriaAsync(CrearCategoriaDto dto, CancellationToken ct = default)
    {
        var result = await categorias.CreateAsync(dto, ct);
        if (result is not null)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<CategoriaDto?> UpdateCategoriaAsync(int id, ActualizarCategoriaDto dto,
        CancellationToken ct = default)
    {
        var result = await categorias.UpdateAsync(id, dto, ct);
        if (result is not null)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<bool> DeleteCategoriaAsync(int id, CancellationToken ct = default)
    {
        var result = await categorias.DeleteAsync(id, ct);
        if (result)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public Task<ProveedorDto?> GetProveedorByIdAsync(string id, CancellationToken ct = default)
    {
        return proveedores.GetByIdAsync(id, ct);
    }

    public async Task<ProveedorDto?> CreateProveedorAsync(CrearProveedorDto dto, CancellationToken ct = default)
    {
        var result = await proveedores.CreateAsync(dto, ct);
        if (result is not null)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<ProveedorDto?> UpdateProveedorAsync(string id, ActualizarProveedorDto dto,
        CancellationToken ct = default)
    {
        var result = await proveedores.UpdateAsync(id, dto, ct);
        if (result is not null)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<bool> DeleteProveedorAsync(string id, CancellationToken ct = default)
    {
        // No se permite borrar un proveedor que todavía esté asociado a un Funko.
        var asociados = await funkos.GetAllAsync(ct);
        if (asociados.Any(x => x.ProveedorId == id))
            return false;
        var result = await proveedores.DeleteAsync(id, ct);
        if (result)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<IReadOnlyList<FunkoDto>> GetAllFunkosAsync(CancellationToken ct = default)
    {
        var json = await cache.GetStringAsync(CatalogoKey, ct);
        if (json is not null)
        {
            var cached = JsonSerializer.Deserialize<List<FunkoDto>>(json);
            if (cached is not null)
                return cached;
        }

        var lista = await funkos.GetAllAsync(ct);
        var cats = await categorias.GetAllAsync(ct);
        var provs = await proveedores.GetAllAsync(ct);
        var catMap = cats.ToDictionary(x => x.Id, x => x.Nombre);
        var provMap = provs.ToDictionary(x => x.Id, x => x.Nombre);
        var resultado = lista.Select(x => x with
        {
            CategoriaNombre = catMap.GetValueOrDefault(x.CategoriaId, "Sin categoría"),
            ProveedorNombre = provMap.GetValueOrDefault(x.ProveedorId, "Proveedor no disponible")
        }).ToList();

        await cache.SetStringAsync(CatalogoKey, JsonSerializer.Serialize(resultado), CacheOptions, ct);
        return resultado;
    }

    public async Task<FunkoDto?> GetFunkoByIdAsync(long id, CancellationToken ct = default)
    {
        return (await GetAllFunkosAsync(ct)).FirstOrDefault(x => x.Id == id);
    }

    public async Task<FunkoDto?> CreateFunkoAsync(Funko funko, CancellationToken ct = default)
    {
        if (await categorias.GetByIdAsync(funko.CategoriaCatalogoId, ct) is null ||
            await proveedores.GetByIdAsync(funko.ProveedorId, ct) is null)
            return null;
        var result = await funkos.CreateAsync(funko, ct);
        if (result is null)
            return null;
        await InvalidarCatalogoAsync(ct);
        return await GetFunkoByIdAsync(result.Id, ct);
    }

    public async Task<FunkoDto?> UpdateFunkoAsync(long id, Funko funko, CancellationToken ct = default)
    {
        if (await categorias.GetByIdAsync(funko.CategoriaCatalogoId, ct) is null ||
            await proveedores.GetByIdAsync(funko.ProveedorId, ct) is null)
            return null;
        var result = await funkos.UpdateAsync(id, funko, ct);
        if (result is null)
            return null;
        await InvalidarCatalogoAsync(ct);
        return await GetFunkoByIdAsync(id, ct);
    }

    public async Task<bool> DeleteFunkoAsync(long id, CancellationToken ct = default)
    {
        var result = await funkos.DeleteAsync(id, ct);
        if (result)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<bool> RestoreFunkoAsync(long id, CancellationToken ct = default)
    {
        var result = await funkos.RestoreAsync(id, ct);
        if (result)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    public async Task<bool> ComprarAsync(IReadOnlyCollection<LineaCarrito> lineas, CancellationToken ct = default)
    {
        var result = await funkos.ComprarAsync(lineas, ct);
        if (result)
            await InvalidarCatalogoAsync(ct);
        return result;
    }

    private Task InvalidarCatalogoAsync(CancellationToken ct)
    {
        return cache.RemoveAsync(CatalogoKey, ct);
    }
}