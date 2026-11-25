using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("marca")]
public class Marca
{
    [Key]
    [Column("id_marca")]
    public int MarcaId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("marca_usuario")]
    public int UsuarioId { get; set; }

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
