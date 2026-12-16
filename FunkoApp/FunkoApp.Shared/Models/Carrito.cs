namespace FunkoApp.Shared.Models;

/// <summary>
/// Línea de la cesta: un funko, con la cantidad que lleva el visitante.
/// </summary>
/// <param name="FunkoId">Identificador del funko.</param>
/// <param name="Nombre">Nombre del funko, para pintar la línea sin consultar nada.</param>
/// <param name="PrecioUnitario">Precio unitario final (IVA incluido) al añadirlo.</param>
/// <param name="Cantidad">Unidades de esa línea.</param>
public record LineaCarrito(long FunkoId, string Nombre, decimal PrecioUnitario, int Cantidad)
{
    /// <summary>Último stock conocido; el servidor lo vuelve a comprobar al comprar.</summary>
<<<<<<< HEAD
    public int StockDisponible { get; init; }
=======
    public int StockDisponible
    {
        get; init;
    }
>>>>>>> dev
}

/// <summary>
/// La cesta de una cuenta o sesión: una línea por funko. El objeto entero se guarda en la
/// sesión serializado como JSON (con SetJson/GetJson).
/// </summary>
public class Carrito
{
    /// <summary>Líneas de la cesta.</summary>
    public List<LineaCarrito> Lineas { get; set; } = [];
}
