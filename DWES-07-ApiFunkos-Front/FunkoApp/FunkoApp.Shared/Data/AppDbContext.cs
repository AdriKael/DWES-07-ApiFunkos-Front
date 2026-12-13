using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data;

/// <summary>
/// Contexto de EF Core contra la base de datos en memoria.
/// Vive en Data/, que es donde va el DbContext; los servicios lo reciben
/// por inyección de dependencias y nunca crean uno nuevo a mano.
/// Es un <see cref="IdentityDbContext{TUser}"/> con un único contexto: las tablas de
/// Identity (AspNetUsers, AspNetRoles...) y la del catálogo conviven en el mismo
/// esquema, que es lo que pide la tarea 11 con su <c>AppDbContext</c>.
/// </summary>
/// <param name="options">Opciones del contexto (las monta DatabaseConfig).</param>
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser>(options)
{
    /// <summary>Funkos del catálogo.</summary>
    public DbSet<Funko> Funkos => Set<Funko>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Obligatorio: sin esta llamada, Identity no crea sus tablas y el arranque
        // falla al intentar leer un usuario que no existe en el esquema.
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Funko>(entity =>
        {
            entity.HasKey(f => f.Id);

            entity.Property(f => f.Nombre).HasMaxLength(200).IsRequired();

            // Índice único en el nombre: es la garantía de que no se puede repetir,
            // y el motivo de que CreateAsync devuelva null si ya existe.
            entity.HasIndex(f => f.Nombre).IsUnique();

            // Las etiquetas se quedan como colección en memoria: el enunciado pide
            // EF Core InMemory como persistencia de laboratorio, así que no hace falta
            // la conversión a una sola columna de texto que usa el ejemplo en SQLite.
            entity.Property(f => f.Etiquetas);
        });
    }
}
