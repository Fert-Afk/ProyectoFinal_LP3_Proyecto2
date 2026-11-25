using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("rol")]
public class Rol
{
    [Key]
    [Column("id_rol")]
    public int RolId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("nombre_rol")]
    public string NombreRol { get; set; } = string.Empty;

    public ICollection<AsignarRol> Asignaciones { get; set; } = new List<AsignarRol>();
}
