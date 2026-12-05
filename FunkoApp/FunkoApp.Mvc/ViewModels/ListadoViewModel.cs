using FunkoApp.Shared.Dtos;

namespace FunkoApp.Mvc.ViewModels;

/// <summary>
/// ViewModel del listado del catálogo: lo que la vista del listado necesita, nada más.
/// La vista no pinta la entidad Funko: pinta este modelo, que ya trae calculados
/// el recuento y el estado del listado.
/// </summary>
/// <param name="Funkos">Funkos que se pintan en el listado.</param>
public record ListadoViewModel(IReadOnlyList<FunkoDto> Funkos)
{
    /// <summary>Total de funkos del listado.</summary>
    public int Total => Funkos.Count;

    /// <summary>Si el listado tiene algo que pintar.</summary>
    public bool HayFunkos => Funkos.Count > 0;

    /// <summary>Cuántos funkos del listado son novedades.</summary>
    public int Novedades => Funkos.Count(f => f.EsNovedad);
}
