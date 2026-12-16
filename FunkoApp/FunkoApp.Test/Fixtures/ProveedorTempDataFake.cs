using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace FunkoApp.Test.Fixtures;

/// <summary>
/// Proveedor de TempData de prueba: lo guardado vive en un diccionario y no en cookies,
/// para poder comprobar los avisos de PRG de los controladores sin navegador.
/// </summary>
public class ProveedorTempDataFake : ITempDataProvider
{
    /// <summary>Almacén de TempData: clave y valor.</summary>
    private readonly Dictionary<string, object> _datos = new();

    /// <inheritdoc />
    public IDictionary<string, object> LoadTempData(HttpContext context) => _datos;

    /// <inheritdoc />
    public void SaveTempData(HttpContext context, IDictionary<string, object> values)
    {
        _datos.Clear();
        foreach (var (clave, valor) in values)
        {
            _datos[clave] = valor;
        }
    }
}
