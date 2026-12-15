namespace FunkoApp.Shared.Models;

/// <summary>Categoría normalizada del catálogo.</summary>
public class CategoriaCatalogo
{
    public int Id
    {
        get; set;
    }
    public string Nombre { get; set; } = string.Empty;
    public ICollection<Funko> Funkos { get; set; } = new List<Funko>();
}
