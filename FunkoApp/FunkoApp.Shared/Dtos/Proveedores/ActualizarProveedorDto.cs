using System.ComponentModel.DataAnnotations;
namespace FunkoApp.Shared.Dtos.Proveedores;

public class ActualizarProveedorDto
{
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty; [StringLength(200)] public string Contacto { get; set; } = string.Empty; [StringLength(100)] public string Pais { get; set; } = string.Empty;
}
