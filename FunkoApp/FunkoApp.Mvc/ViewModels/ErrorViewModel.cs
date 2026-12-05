namespace FunkoApp.Mvc.ViewModels;

/// <summary>
/// ViewModel de la página de error del sistema UseExceptionHandler.
/// </summary>
/// <param name="Ruta">Ruta de la petición que falló.</param>
/// <param name="Mensaje">Detalle del fallo; se muestra solo si lo hay.</param>
public record ErrorViewModel(string? Ruta, string? Mensaje);
