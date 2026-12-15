using FunkoApp.Shared.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FunkoApp.Shared.Data.Seed;

/// <summary>Proveedores de ejemplo con identificadores estables compatibles con FunkoSeeder.</summary>
public static class ProveedorSeeder
{
    public const string GrupoCladellasId = "64b000000000000000000001";
    public const string ExtendedPlayId = "64b000000000000000000002";
    public const string KilumioId = "64b000000000000000000003";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var database = services.GetRequiredService<IMongoDatabase>();
        var collection = database.GetCollection<Proveedor>("proveedores");

        var proveedores = new[]
        {
            new Proveedor
            {
                Id = ObjectId.Parse(GrupoCladellasId),
                Nombre = "Grupo Cladellas",
                Contacto = "exportaciones@grupocladellas.com",
                Pais = "España"
            },
            new Proveedor
            {
                Id = ObjectId.Parse(ExtendedPlayId),
                Nombre = "Extended Play",
                Contacto = "exportaciones@extendedplay.com",
                Pais = "España"
            },
            new Proveedor
            {
                Id = ObjectId.Parse(KilumioId),
                Nombre = "Kilumio",
                Contacto = "exportaciones@kilumio.com",
                Pais = "España"
            }
        };

        // Upsert idempotente: garantiza que los tres proveedores existen incluso si
        // la colección ya contenía datos de una ejecución anterior.
        foreach (var proveedor in proveedores)
        {
            await collection.ReplaceOneAsync(
                x => x.Id == proveedor.Id,
                proveedor,
                new ReplaceOptions { IsUpsert = true },
                ct);
        }
    }
}
