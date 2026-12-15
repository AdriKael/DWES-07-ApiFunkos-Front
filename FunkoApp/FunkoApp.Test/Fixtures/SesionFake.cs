using Microsoft.AspNetCore.Http;

namespace FunkoApp.Test.Fixtures;

/// <summary>
/// Sesión de prueba: un <see cref="ISession"/> que guarda las claves en un diccionario,
/// sin servidor ni cookies. Es el equivalente al "IValueProvider de prueba" del ejemplo:
/// un doble sencillo escrito aquí, en el proyecto de tests, para poder probar el servicio
/// de la cesta sin montar una petición HTTP de verdad.
/// </summary>
public class SesionFake : ISession
{
    /// <summary>Almacén de la sesión: clave y valor serializado en bytes.</summary>
    private readonly Dictionary<string, byte[]> _datos = new();

    /// <inheritdoc />
    public bool IsAvailable => true;

    /// <inheritdoc />
    public string Id { get; } = "sesion-de-prueba";

    /// <inheritdoc />
    public IEnumerable<string> Keys => _datos.Keys;

    /// <inheritdoc />
    public void Clear() => _datos.Clear();

    /// <inheritdoc />
    public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    /// <inheritdoc />
    public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    /// <inheritdoc />
    public void Remove(string key) => _datos.Remove(key);

    /// <inheritdoc />
    public void Set(string key, byte[] value) => _datos[key] = value;

    /// <inheritdoc />
    public bool TryGetValue(string key, out byte[] value) => _datos.TryGetValue(key, out value!);
}
