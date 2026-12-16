using FunkoApp.Shared.Models;
using MongoDB.Driver;
namespace FunkoApp.Shared.Infrastructures;

public static class MongoConfig
{
    public static IServiceCollection AddMongoProveedores(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration["MongoDB:ConnectionString"] ?? "mongodb://localhost:27017";
        var database = configuration["MongoDB:DatabaseName"] ?? "funkos";
        services.AddSingleton<IMongoClient>(_ => new MongoClient(connection));
        services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(database));
        services.AddSingleton(sp => sp.GetRequiredService<IMongoDatabase>().GetCollection<Proveedor>("proveedores"));
        return services;
    }
}
