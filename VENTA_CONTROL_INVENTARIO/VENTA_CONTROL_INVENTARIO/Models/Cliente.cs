using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("cliente")]
public class Cliente
{
    [Key]
    [Column("id_cliente")]
    public int ClienteId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("apellido")]
    public string Apellido { get; set; } = string.Empty;

    [MaxLength(20)]
    [Column("sexo")]
    public string? Sexo { get; set; }

    [Column("cliente_usuario")]
    public int UsuarioId { get; set; }

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
