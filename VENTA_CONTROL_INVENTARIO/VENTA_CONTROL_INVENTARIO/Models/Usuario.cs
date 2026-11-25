using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("usuario")]
public class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int UsuarioId { get; set; }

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

    [MaxLength(20)]
    [Column("dni")]
    public string? Dni { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("alias")]
    public string Alias { get; set; } = string.Empty;

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; }

    public ICollection<Marca> Marcas { get; set; } = new List<Marca>();
    public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<Proveedor> Proveedores { get; set; } = new List<Proveedor>();
    public ICollection<Adquisicion> Adquisiciones { get; set; } = new List<Adquisicion>();
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    public ICollection<AsignarRol> AsignacionesRol { get; set; } = new List<AsignarRol>();
}
