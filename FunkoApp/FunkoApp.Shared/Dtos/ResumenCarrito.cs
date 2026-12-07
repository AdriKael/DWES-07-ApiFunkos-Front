namespace FunkoApp.Shared.Dtos;

/// <summary>
/// Resumen del carrito para el componente de vista: unidades y total.
/// </summary>
/// <param name="Unidades">Unidades que hay en el carrito.</param>
/// <param name="Total">Importe total del carrito.</param>
public record ResumenCarrito(int Unidades, decimal Total);
