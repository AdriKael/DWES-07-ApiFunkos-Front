using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace FunkoApp.Shared.Extensions;

/// <summary>
/// Extensiones de la sesión para guardar objetos completos.
/// La sesión solo almacena cadenas, así que cualquier objeto va y viene por JSON:
/// <c>SetJson</c> serializa al guardar y <c>GetJson</c> devuelve el objeto o el
/// default del tipo si la clave no existe (la primera visita no tiene nada escrito).
/// </summary>
public static class SessionExtensions
{
    /// <summary>Guarda un objeto en la sesión serializado como JSON.</summary>
    /// <param name="session">Sesión de la petición.</param>
    /// <param name="clave">Clave donde guardar.</param>
    /// <param name="valor">Objeto a guardar.</param>
    public static void SetJson(this ISession session, string clave, object valor) =>
        session.SetString(clave, JsonSerializer.Serialize(valor));

    /// <summary>Recupera un objeto de la sesión.</summary>
    /// <typeparam name="T">Tipo del objeto guardado.</typeparam>
    /// <param name="session">Sesión de la petición.</param>
    /// <param name="clave">Clave donde se guardó.</param>
    /// <returns>El objeto, o el default del tipo si la clave no existe.</returns>
    public static T? GetJson<T>(this ISession session, string clave)
    {
        var texto = session.GetString(clave);
        return texto is null ? default : JsonSerializer.Deserialize<T>(texto);
    }
}
