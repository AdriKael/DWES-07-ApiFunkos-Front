namespace FunkoApp.Shared.Models;

/// <summary>
/// Línea de la cesta: un funko, con la cantidad que lleva el visitante.
/// </summary>
/// <param name="FunkoId">Identificador del funko.</param>
/// <param name="Nombre">Nombre del funko, para pintar la línea sin consultar nada.</param>
/// <param name="PrecioReferencia">Precio de referencia del funko al añadirlo.</param>
/// <param name="Cantidad">Unidades de esa línea.</param>
public record LineaCarrito(long FunkoId, string Nombre, decimal PrecioReferencia, int Cantidad);

/// <summary>
/// La cesta del visitante: una línea por funko. El objeto entero se guarda en la
/// sesión serializado como JSON (con SetJson/GetJson).
/// </summary>
public class Carrito
{
    /// <summary>Líneas de la cesta.</summary>
    public List<LineaCarrito> Lineas { get; set; } = [];
}
