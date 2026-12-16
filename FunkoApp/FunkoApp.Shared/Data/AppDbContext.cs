using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FunkoApp.Shared.Data;

/// <summary>
<<<<<<< HEAD
/// Contexto de EF Core contra la base de datos en memoria.
=======
/// Contexto de EF Core contra PostgreSQL.
>>>>>>> dev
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
<<<<<<< HEAD
=======
    public DbSet<CategoriaCatalogo> Categorias => Set<CategoriaCatalogo>();
    // Proveedores se almacenan en MongoDB y no forman parte de este DbContext.
>>>>>>> dev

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

<<<<<<< HEAD
            // Las etiquetas se quedan como colección en memoria: el enunciado pide
            // EF Core InMemory como persistencia de laboratorio, así que no hace falta
            // la conversión a una sola columna de texto que usa el ejemplo en SQLite.
            entity.Property(f => f.Etiquetas);
        });
=======
            // Las etiquetas se almacenan como array de texto de PostgreSQL mediante el soporte
            // de colecciones primitivas de Npgsql.
            entity.Property(f => f.Etiquetas);
            entity.HasOne(f => f.CategoriaCatalogo).WithMany(c => c.Funkos).HasForeignKey(f => f.CategoriaCatalogoId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CategoriaCatalogo>(entity => { entity.HasKey(x => x.Id); entity.Property(x => x.Nombre).HasMaxLength(100).IsRequired(); entity.HasIndex(x => x.Nombre).IsUnique(); });
>>>>>>> dev
    }
}
