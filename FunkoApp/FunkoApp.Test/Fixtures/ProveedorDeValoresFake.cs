using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FunkoApp.Test.Fixtures;

/// <summary>
/// Proveedor de valores de prueba para el model binding: devuelve lo que se le haya
/// guardado bajo cada nombre de campo. Es el "IValueProvider de prueba" con el que el
/// ejemplo del profesor prueba su binder de decimales.
/// </summary>
public class ProveedorDeValoresFake : IValueProvider
{
    /// <summary>Campos del formulario de prueba: nombre y valor.</summary>
    private readonly Dictionary<string, string> _campos;

    /// <summary>
    /// Crea el proveedor con los campos de un formulario de prueba.
    /// </summary>
    /// <param name="campos">Pares nombre/valor que recibirá el binder.</param>
    public ProveedorDeValoresFake(Dictionary<string, string> campos) => _campos = campos;

    /// <inheritdoc />
    public bool ContainsPrefix(string prefix) => _campos.Keys.Any(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

    /// <inheritdoc />
    public ValueProviderResult GetValue(string key) =>
        _campos.TryGetValue(key, out var valor)
            ? new ValueProviderResult(valor)
            : ValueProviderResult.None;
}
