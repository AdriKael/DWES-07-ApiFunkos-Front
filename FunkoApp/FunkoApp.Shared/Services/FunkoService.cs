using FunkoApp.Shared.Data;
using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Mappers;
using FunkoApp.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Services;

/// <summary>
/// Implementación del catálogo sobre EF Core en memoria.
/// Primary constructor: los parámetros ya son los campos, sin repetir el mapeo a mano.
/// </summary>
/// <param name="context">Contexto de la base de datos.</param>
/// <param name="logger">Logger del servicio.</param>
public class FunkoService(AppDbContext context, ILogger<FunkoService> logger) : IFunkoService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<FunkoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Leyendo el catálogo completo");

        var funkos = await context.Funkos
            .AsNoTracking()
            .OrderBy(f => f.Nombre)
            .ToListAsync(cancellationToken);

        // Information al listar: cada lectura del catálogo deja su trazo (punto 23).
        logger.LogInformation("Listando el catálogo completo: {Total} funkos", funkos.Count);

        return funkos.ToDtoList();
    }

    /// <inheritdoc />
    public async Task<FunkoDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Leyendo el funko {Id}", id);

        var funko = await context.Funkos
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        return funko.ToDto();
    }

    /// <inheritdoc />
    public async Task<FunkoDto?> CreateAsync(Funko funko, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Creando el funko {Nombre}", funko.Nombre);

        // Comprobación previa: el índice único es la red de seguridad de la base de datos,
        // pero avisar aquí permite devolver null sin llegar a lanzar la excepción.
        var yaExiste = await context.Funkos
            .AnyAsync(f => f.Nombre == funko.Nombre, cancellationToken);

        if (yaExiste)
        {
            logger.LogWarning("Ya existe un funko llamado {Nombre}", funko.Nombre);
            return null;
        }

        try
        {
            context.Funkos.Add(funko);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Caso de dos peticiones simultáneas con el mismo nombre: gana una, la otra recibe null.
            // Error con excepción: el fallo del guardado queda en el registro con su pila (punto 23).
            logger.LogError(ex, "No se pudo crear {Nombre}: error al guardar en la base de datos", funko.Nombre);
            context.Entry(funko).State = EntityState.Detached;
            return null;
        }

        return funko.ToDto();
    }

    /// <inheritdoc />
    public async Task<FunkoDto?> UpdateAsync(long id, Funko funko, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Actualizando el funko {Id}", id);

        var existente = await context.Funkos.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (existente is null)
        {
            return null;
        }

        // Comprobación previa, la misma que en CreateAsync: el índice único es la red de
        // seguridad de la base de datos, pero avisar aquí permite devolver null sin llegar
        // a lanzar la excepción (y con EF Core InMemory, que no hace cumplir los índices
        // únicos, es la única garantía de no repetir nombre).
        var yaExiste = await context.Funkos
            .AnyAsync(f => f.Nombre == funko.Nombre && f.Id != id, cancellationToken);

        if (yaExiste)
        {
            logger.LogWarning("Ya existe otro funko llamado {Nombre}", funko.Nombre);
            return null;
        }

        // No se cambia el Id: el que manda es el de la URL.
        // Activo tampoco se toca aquí: lo cambia solo la baja lógica de DeleteAsync.
        existente.Nombre = funko.Nombre;
        existente.Categoria = funko.Categoria;
        existente.Anio = funko.Anio;
        existente.PrecioReferencia = funko.PrecioReferencia;
        existente.EsNovedad = funko.EsNovedad;
        existente.Imagen = funko.Imagen;

        // Las etiquetas se sustituyen enteras: el formulario manda la lista completa.
        // Se asigna una lista nueva (y no se limpia la vieja) porque EF Core rastrea la
        // colección original y sólo detecta el cambio si recibe otra instancia.
        existente.Etiquetas = funko.Etiquetas.ToList();

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Error con excepción: el fallo del guardado queda en el registro con su pila (punto 23).
            logger.LogError(ex, "No se pudo actualizar {Id}: error al guardar el funko {Nombre}", id, funko.Nombre);
            return null;
        }

        return existente.ToDto();
    }


    /// <inheritdoc />
    public async Task<bool> RestoreAsync(long id, CancellationToken cancellationToken = default)
    {
        var existente = await context.Funkos.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
        if (existente is null) return false;
        existente.Activo = true;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> ComprarAsync(IReadOnlyCollection<LineaCarrito> lineas, CancellationToken cancellationToken = default)
    {
        if (lineas.Count == 0 || lineas.Any(l => l.Cantidad <= 0)) return false;

        var ids = lineas.Select(l => l.FunkoId).Distinct().ToList();
        var funkos = await context.Funkos
            .Where(f => ids.Contains(f.Id) && f.Activo)
            .ToListAsync(cancellationToken);

        // Primero se valida todo el pedido: si una sola línea falla, no se descuenta nada.
        if (funkos.Count != ids.Count)
            return false;

        foreach (var linea in lineas)
        {
            var disponible = funkos.First(f => f.Id == linea.FunkoId).Stock;

            if (disponible < linea.Cantidad)
            {
                // Warning sin stock: el pedido se rechaza entero y queda el aviso en el registro.
                logger.LogWarning("Stock insuficiente para el funko {FunkoId}: quedan {Stock} unidades y se piden {Cantidad}",
                    linea.FunkoId, disponible, linea.Cantidad);
                return false;
            }
        }

        foreach (var linea in lineas)
            funkos.First(f => f.Id == linea.FunkoId).Stock -= linea.Cantidad;

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Compra realizada: {Lineas} líneas", lineas.Count);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        logger.LogDebug("Dando de baja el funko {Id}", id);

        var existente = await context.Funkos.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

        if (existente is null)
        {
            return false;
        }

        // Baja lógica (tarea 5 de la práctica): el funko se conserva en la base de datos
        // pero deja de estar en el catálogo al quedar marcado como inactivo.
        existente.Activo = false;
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
