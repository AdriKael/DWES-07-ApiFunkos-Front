using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Models;

namespace FunkoApp.Shared.Services.Cart;

/// <summary>
/// La cesta del visitante, guardada en la sesión.
/// </summary>
public interface ICartService
{
    /// <summary>Líneas actuales de la cesta.</summary>
<<<<<<< HEAD
    IReadOnlyList<LineaCarrito> Lineas { get; }
=======
    IReadOnlyList<LineaCarrito> Lineas
    {
        get;
    }
>>>>>>> dev

    /// <summary>
    /// Añade un funko a la cesta; si ya está, sube la cantidad de su línea.
    /// </summary>
    /// <param name="funko">Funko a añadir.</param>
    bool Anadir(FunkoDto funko);

    /// <summary>Reduce en una unidad la cantidad de una línea.</summary>
    bool Reducir(long funkoId);

    /// <summary>Quita la línea de un funko.</summary>
    /// <param name="funkoId">Identificador del funko.</param>
    /// <returns>True si había una línea que quitar.</returns>
    bool Quitar(long funkoId);

    /// <summary>Vacía la cesta entera.</summary>
    void Vaciar();

    /// <summary>Resumen de la cesta (unidades y total) para el componente de vista.</summary>
    /// <returns>El resumen con lo que hay ahora mismo.</returns>
    ResumenCarrito Resumen();
}
