using System.Text.RegularExpressions;
using FunkoApp.Shared.Models;
using FunkoApp.Shared.Repositories.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FunkoApp.Shared.Repositories.Implementations;

public class ProveedorRepository(IMongoCollection<Proveedor> collection) : IProveedorRepository
{
    public Task<List<Proveedor>> GetAllAsync(CancellationToken ct = default)
    {
        return collection.Find(FilterDefinition<Proveedor>.Empty).SortBy(x => x.Nombre).ToListAsync(ct);
    }

    public Task<Proveedor> GetByIdAsync(ObjectId id, CancellationToken ct = default)
    {
        return collection.Find(x => x.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<bool> ExistsAsync(string nombre, ObjectId? exceptId = null, CancellationToken ct = default)
    {
        var filter = Builders<Proveedor>.Filter.Regex(x => x.Nombre,
            new BsonRegularExpression("^" + Regex.Escape(nombre) + "$", "i"));
        if (exceptId.HasValue)
            filter = Builders<Proveedor>.Filter.And(filter, Builders<Proveedor>.Filter.Ne(x => x.Id, exceptId.Value));
        return await collection.CountDocumentsAsync(filter, cancellationToken: ct) > 0;
    }

    public async Task<Proveedor> AddAsync(Proveedor proveedor, CancellationToken ct = default)
    {
        await collection.InsertOneAsync(proveedor, cancellationToken: ct);
        return proveedor;
    }

    public async Task<Proveedor?> UpdateAsync(ObjectId id, Proveedor proveedor, CancellationToken ct = default)
    {
        var result = await collection.ReplaceOneAsync(x => x.Id == id, proveedor, cancellationToken: ct);
        return result.MatchedCount > 0 ? proveedor : null;
    }

    public async Task<bool> DeleteAsync(ObjectId id, CancellationToken ct = default)
    {
        var result = await collection.DeleteOneAsync(x => x.Id == id, ct);
        return result.DeletedCount > 0;
    }
}