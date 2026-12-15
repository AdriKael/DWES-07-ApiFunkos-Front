using System.Collections.Concurrent;

namespace FunkoApp.Shared.Services.Visitas;

/// <summary>
/// Implementación del contador de vistas sobre un diccionario compartido.
/// Es el "contador de altas en un servicio AddSingleton" del punto 17: una sola
/// instancia para toda la aplicación, la misma para todas las peticiones, de modo
/// que tres visitas seguidas al mismo funko ven 1, 2, 3 venga quien venga.
/// El diccionario es concurrente porque las peticiones llegan a la vez.
/// </summary>
public class ContadorVistas : IContadorVistas
{
    /// <summary>Vistas acumuladas por funko.</summary>
    private readonly ConcurrentDictionary<long, int> _vistas = new();

    /// <inheritdoc />
    public int Incrementar(long funkoId) => _vistas.AddOrUpdate(funkoId, 1, (_, actuales) => actuales + 1);

    /// <inheritdoc />
    public int De(long funkoId) => _vistas.GetValueOrDefault(funkoId);
}
