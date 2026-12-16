using System.ComponentModel.DataAnnotations;
namespace FunkoApp.Shared.Dtos.Categorias;

public class CrearCategoriaDto
{
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
}
