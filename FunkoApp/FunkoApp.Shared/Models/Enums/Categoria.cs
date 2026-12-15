namespace FunkoApp.Shared.Models.Enums;

/// <summary>
/// Categorías del catálogo de Funkos.
/// El enunciado pone <c>Categoria</c> como propiedad del Funko; como en el ejemplo
/// (<c>ProductCategory</c>), la categoría es un enum y no una entidad, de modo que la
/// vista de categorías puede recorrer los valores y el formulario enlazarlos sin tabla aparte.
/// </summary>
public enum Categoria
{
    /// <summary>Personajes y series de Marvel.</summary>
    Marvel,

    /// <summary>Personajes y series de DC.</summary>
    Dc,

    /// <summary>Personajes de anime y manga.</summary>
    Anime,

    /// <summary>Personajes de cine.</summary>
    Cine,

    /// <summary>Personajes de series de televisión.</summary>
    Series,

    /// <summary>Artistas y bandas de música.</summary>
    Musica,

    /// <summary>Personajes de videojuegos.</summary>
    Videojuegos,

    /// <summary>Deportistas.</summary>
    Deportes
}
