using FunkoApp.Shared.Dtos;
using FunkoApp.Shared.Extensions;
using FunkoApp.Shared.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

namespace FunkoApp.Shared.Services.Cart;

/// <summary>
/// Implementación de la cesta en sesión, con una clave independiente por usuario autenticado.
/// La cesta pide la sesión y la identidad al contexto (HttpContext.Session y User) y, si no hay petición
/// detrás, lanza una <see cref="InvalidOperationException"/> con mensaje claro en lugar
/// de un NullReferenceException a medias. El objeto entero se guarda con SetJson.
/// </summary>
/// <param name="accessor">Acceso al HttpContext de la petición.</param>
/// <param name="logger">Logger del servicio.</param>
public class CartService(IHttpContextAccessor accessor, ILogger<CartService> logger) : ICartService
{
    /// <summary>Clave de la cesta dentro de la sesión.</summary>
    private const string ClaveAnonimo = "carrito:anonimo";

    /// <summary>Clave distinta para cada cuenta autenticada dentro de la sesión.</summary>
    private string Clave
    {
        get
        {
            var usuarioId = accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrWhiteSpace(usuarioId)
                ? ClaveAnonimo
                : $"carrito:usuario:{usuarioId}";
        }
    }

    /// <summary>
    /// Sesión de la petición actual.
    /// </summary>
    private ISession Sesion => accessor.HttpContext?.Session
        ?? throw new InvalidOperationException(
            "El carrito necesita la sesión: falta UseSession() en el pipeline o no hay petición detrás.");

    /// <inheritdoc />
    public IReadOnlyList<LineaCarrito> Lineas => Cargar().Lineas;

    /// <inheritdoc />
    public bool Anadir(FunkoDto funko)
    {
        var carrito = Cargar();
        var linea = carrito.Lineas.FirstOrDefault(l => l.FunkoId == funko.Id);

        // El límite se comprueba en servidor, nunca solo en el botón de la vista.
<<<<<<< HEAD
        if (funko.Stock <= 0 || (linea?.Cantidad ?? 0) >= funko.Stock) return false;
=======
        if (funko.Stock <= 0 || (linea?.Cantidad ?? 0) >= funko.Stock)
            return false;
>>>>>>> dev

        if (linea is null)
        {
            carrito.Lineas.Add(new LineaCarrito(funko.Id, funko.Nombre, funko.PrecioFinal, 1)
<<<<<<< HEAD
                { StockDisponible = funko.Stock });
=======
            {
                StockDisponible = funko.Stock
            });
>>>>>>> dev
        }
        else
        {
            carrito.Lineas[carrito.Lineas.IndexOf(linea)] = linea with
<<<<<<< HEAD
                { Cantidad = linea.Cantidad + 1, StockDisponible = funko.Stock };
=======
            {
                Cantidad = linea.Cantidad + 1,
                StockDisponible = funko.Stock
            };
>>>>>>> dev
        }

        Guardar(carrito);
        logger.LogInformation("Funko {Id} añadido a la cesta", funko.Id);
        return true;
    }

    /// <inheritdoc />
    public bool Reducir(long funkoId)
    {
        var carrito = Cargar();
        var linea = carrito.Lineas.FirstOrDefault(l => l.FunkoId == funkoId);
<<<<<<< HEAD
        if (linea is null) return false;
        if (linea.Cantidad <= 1) carrito.Lineas.Remove(linea);
        else carrito.Lineas[carrito.Lineas.IndexOf(linea)] = linea with { Cantidad = linea.Cantidad - 1 };
=======
        if (linea is null)
            return false;
        if (linea.Cantidad <= 1)
            carrito.Lineas.Remove(linea);
        else
            carrito.Lineas[carrito.Lineas.IndexOf(linea)] = linea with
            {
                Cantidad = linea.Cantidad - 1
            };
>>>>>>> dev
        Guardar(carrito);
        return true;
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
            carrito.Lineas.Sum(l => l.PrecioUnitario * l.Cantidad));
    }

    /// <summary>Carga la cesta de la sesión; si no hay nada, devuelve una vacía.</summary>
    /// <returns>La cesta del visitante.</returns>
    private Carrito Cargar() => Sesion.GetJson<Carrito>(Clave) ?? new Carrito();

    /// <summary>Guarda la cesta completa en la sesión.</summary>
    /// <param name="carrito">Cesta a guardar.</param>
    private void Guardar(Carrito carrito) => Sesion.SetJson(Clave, carrito);
}
