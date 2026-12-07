using FluentAssertions;
using FunkoApp.Shared.Data;
using FunkoApp.Shared.Data.Seed;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NUnit.Framework;

namespace FunkoApp.Test.Unit.Seed;

/// <summary>
/// Tests unitarios de la semilla de usuarios (<see cref="UserSeeder"/>).
/// Los gestores de Identity son reales, montados sobre un AppDbContext InMemory:
/// así se prueba de verdad qué crea la semilla y qué deja de hacer cuando ya hay
/// datos. Patrón AAA en todos los casos.
/// </summary>
[TestFixture]
[Category("Unit")]
public class UserSeederTests
{
    private AppDbContext _context = null!;

    [SetUp]
    public void SetUp()
    {
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"usuarios-test-{Guid.NewGuid():N}")
            .Options;
        _context = new AppDbContext(opciones);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Monta los gestores de Identity reales sobre el contexto de prueba.
    /// </summary>
    /// <param name="opciones">Opciones de Identity (por defecto, las de fábrica).</param>
    /// <returns>La semilla lista para usar, con sus gestores.</returns>
    private UserSeeder CrearSemilla(IdentityOptions? opciones = null)
    {
        var usuarios = new UserManager<AppUser>(
            new UserStore<AppUser, IdentityRole, AppDbContext>(_context),
            Options.Create(opciones ?? new IdentityOptions()),
            new PasswordHasher<AppUser>(),
            Array.Empty<IUserValidator<AppUser>>(),
            new IPasswordValidator<AppUser>[] { new PasswordValidator<AppUser>() },
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            new ServiceCollection().BuildServiceProvider(),
            NullLogger<UserManager<AppUser>>.Instance);

        var roles = new RoleManager<IdentityRole>(
            new RoleStore<IdentityRole, AppDbContext>(_context),
            Array.Empty<IRoleValidator<IdentityRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            NullLogger<RoleManager<IdentityRole>>.Instance);

        return new UserSeeder(usuarios, roles, NullLogger<UserSeeder>.Instance);
    }

    [Test]
    public async Task SeedAsync_SinUsuarios_CreaElRolAdminYLaCuenta()
    {
        // Arrange
        var semilla = CrearSemilla();

        // Act
        await semilla.SeedAsync();

        // Assert
        _context.Roles.Should().ContainSingle().Which.Name.Should().Be(UserSeeder.RolAdmin);

        var admin = _context.Users.Should().ContainSingle().Subject;
        admin.Email.Should().Be("admin@funkoverse.es");
        admin.EmailConfirmed.Should().BeTrue();
    }

    [Test]
    public async Task SeedAsync_ConUsuariosYaCreados_NoDuplicaLasCuentas()
    {
        // Arrange: la semilla ya corrió una vez.
        var semilla = CrearSemilla();
        await semilla.SeedAsync();

        // Act: recargar la app vuelve a ejecutar la semilla.
        await semilla.SeedAsync();

        // Assert
        _context.Users.Should().ContainSingle("recargar la app no puede duplicar cuentas");
    }

    [Test]
    public async Task SeedAsync_ConElRolYaCreado_NoLoDuplica()
    {
        // Arrange: alguien creó el rol antes que la semilla.
        var semilla = CrearSemilla();
        await semilla.SeedAsync();
        _context.Users.RemoveRange(_context.Users);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act: sin usuarios, la semilla vuelve a correr y encuentra el rol.
        await semilla.SeedAsync();

        // Assert
        _context.Roles.Should().ContainSingle("el rol Admin ya existía y no se repite");
        _context.Users.Should().ContainSingle();
    }

    [Test]
    public async Task SeedAsync_ClaveQueNoCumpleLaPolitica_NoCreaLaCuenta()
    {
        // Arrange: una política de claves que la clave sembrada no cumple.
        var semilla = CrearSemilla(new IdentityOptions
        {
            Password = new PasswordOptions { RequiredLength = 40 }
        });

        // Act
        await semilla.SeedAsync();

        // Assert
        _context.Users.Should().BeEmpty("la política de claves rechaza la cuenta sembrada");
    }
}
