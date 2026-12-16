namespace FunkoApp.Shared.Extensions;

/// <summary>
/// Preferencia de vista del catálogo, guardada en una cookie que escribe el servidor.
/// El nombre y los valores válidos viven aquí para que las dos visiones lean y
/// escriban exactamente lo mismo. Un valor que el servidor no escribió (una cookie
/// manipulada) cae en el modo por defecto en vez de llegar a la vista.
/// </summary>
public static class ViewPreference
{
    /// <summary>Nombre de la cookie de preferencias.</summary>
    public const string CookieName = "preferencia_vista";

    /// <summary>Modo fichas: el catálogo en rejilla de tarjetas.</summary>
    public const string Fichas = "fichas";

    /// <summary>Modo lista: el catálogo en filas compactas.</summary>
    public const string Lista = "lista";

    /// <summary>Modo por defecto, para visitas nuevas y cookies manipuladas.</summary>
    public const string PorDefecto = Fichas;

    /// <summary>Comprueba si un valor de cookie lo escribió el servidor.</summary>
    /// <param name="valor">Valor leído de la cookie.</param>
    /// <returns>True si es uno de los modos válidos.</returns>
    public static bool EsValida(string? valor) => valor is Fichas or Lista;

    /// <summary>Normaliza un valor de cookie al modo que se debe pintar.</summary>
    /// <param name="valor">Valor leído de la cookie.</param>
    /// <returns>El modo válido, o el modo por defecto.</returns>
    public static string Normaliza(string? valor) => EsValida(valor) ? valor! : PorDefecto;
}
