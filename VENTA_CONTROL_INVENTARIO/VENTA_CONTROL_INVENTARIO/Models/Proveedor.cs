using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("proveedor")]
public class Proveedor
{
<<<<<<< HEAD
    [Key]
    [Column("id_proveedor")]
    public int ProveedorId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(30)]
    [Column("telefono")]
    public string? Telefono { get; set; }

    [MaxLength(250)]
    [Column("direccion")]
    public string? Direccion { get; set; }

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; }

    [Column("proveedor_usuario")]
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public ICollection<Adquisicion> Adquisiciones { get; set; } = new List<Adquisicion>();
=======
    public class Proveedor
    {
    }
>>>>>>> 2b0e932886bcd267f7e80a12d66f934c4c776b86
}
