namespace FunkoApp.Shared.Config;

/// <summary>
/// Opciones de la sección <c>Tienda</c> de la configuración (tarea 12 de la práctica,
/// reto del punto 20). Es la clase tipada que convierte el JSON en un objeto que se
/// inyecta como cualquier otro servicio: una sección, una clase, un objeto. Los valores
/// se redefinen por entorno en <c>appsettings.{Entorno}.json</c>, y en desarrollo puede
/// ganarles un secreto de <c>user-secrets</c> o, en producción, una variable de entorno
/// (<c>Tienda__Nombre</c>).
/// </summary>
public record TiendaConfig
{
    /// <summary>Nombre comercial de la tienda; cada entorno trae el suyo.</summary>
    public string Nombre { get; init; } = "";

    /// <summary>Moneda en la que se enseñan los importes; se define en el fichero base.</summary>
    public string Moneda { get; init; } = "";

    /// <summary>Tipo de IVA de la tienda (21 es el 21 %).</summary>
    public decimal Iva { get; init; }
}
