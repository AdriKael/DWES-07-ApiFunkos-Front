using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace FunkoApp.Shared.Services.Cart;

/// <summary>
/// Implementación de la cesta sobre la sesión del visitante.
/// La cesta pide la sesión al contexto (HttpContext.Session) y, si no hay petición
/// detrás, lanza una <see cref="InvalidOperationException"/> con mensaje claro en lugar
/// de un NullReferenceException a medias. El objeto entero se guarda con SetJson.
/// </summary>
/// <param name="accessor">Acceso al HttpContext de la petición.</param>
/// <param name="logger">Logger del servicio.</param>
public class CartService(IHttpContextAccessor accessor, ILogger<CartService> logger) : ICartService
{
    /// <summary>Clave de la cesta dentro de la sesión.</summary>
    private const string Clave = "carrito";

    /// <summary>
    /// Sesión de la petición actual.
    /// </summary>
    private ISession Sesion => accessor.HttpContext?.Session
        ?? throw new InvalidOperationException(
            "El carrito necesita la sesión: falta UseSession() en el pipeline o no hay petición detrás.");

    /// <inheritdoc />
    public IReadOnlyList<LineaCarrito> Lineas => Cargar().Lineas;

    /// <inheritdoc />
    public void Anadir(FunkoDto funko)
    {
        var carrito = Cargar();
        var linea = carrito.Lineas.FirstOrDefault(l => l.FunkoId == funko.Id);

        // Añadir el mismo funko sube la cantidad en la misma línea, en vez de repetirla.
        if (linea is null)
        {
            carrito.Lineas.Add(new LineaCarrito(funko.Id, funko.Nombre, funko.PrecioReferencia, 1));
            logger.LogInformation("Funko {Id} añadido a la cesta", funko.Id);
        }
        else
        {
            carrito.Lineas[carrito.Lineas.IndexOf(linea)] = linea with { Cantidad = linea.Cantidad + 1 };
            logger.LogInformation("Funko {Id} repetido en la cesta: cantidad {Cantidad}", funko.Id, linea.Cantidad + 1);
        }

        Guardar(carrito);
    }

    /// <inheritdoc />
    public bool Quitar(long funkoId)
    {
        var carrito = Cargar();
        var quitada = carrito.Lineas.RemoveAll(l => l.FunkoId == funkoId) > 0;
        Guardar(carrito);
        return quitada;
    }

    /// <inheritdoc />
    public void Vaciar()
    {
        Guardar(new Carrito());
        logger.LogInformation("Cesta vaciada");
    }

    /// <inheritdoc />
    public ResumenCarrito Resumen()
    {
        var carrito = Cargar();
        return new ResumenCarrito(
            carrito.Lineas.Sum(l => l.Cantidad),
            carrito.Lineas.Sum(l => l.PrecioReferencia * l.Cantidad));
    }

    /// <summary>Carga la cesta de la sesión; si no hay nada, devuelve una vacía.</summary>
    /// <returns>La cesta del visitante.</returns>
    private Carrito Cargar() => Sesion.GetJson<Carrito>(Clave) ?? new Carrito();

    /// <summary>Guarda la cesta completa en la sesión.</summary>
    /// <param name="carrito">Cesta a guardar.</param>
    private void Guardar(Carrito carrito) => Sesion.SetJson(Clave, carrito);
}
