using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Infrastructures;

/// <summary>Registra PostgreSQL y MongoDB como almacenes persistentes del catálogo.</summary>
public static class DatabaseConfig
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("FunkoApp")
            ?? "Host=localhost;Port=5432;Database=funkos;Username=funko;Password=funko_dev";

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddMongoProveedores(configuration);

        services.AddScoped<UserSeeder>();
        services.AddScoped<FunkoSeeder>();
        services.AddScoped<CategoriaSeeder>();
        return services;
    }
}
