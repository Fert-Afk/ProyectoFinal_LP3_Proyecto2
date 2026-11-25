using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("asignar_rol")]
public class AsignarRol
{
    [Key]
    [Column("id_asignar_rol")]
    public int AsignarRolId { get; set; }

    [Column("id_rol")]
    public int RolId { get; set; }

    [Column("usuario_asignar_rol")]
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(RolId))]
    public Rol? Rol { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
}
