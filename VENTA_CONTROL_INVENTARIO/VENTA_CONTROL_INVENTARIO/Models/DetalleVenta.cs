using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("detalle_venta")]
public class DetalleVenta
{
<<<<<<< HEAD
    [Key]
    [Column("id_detalle")]
    public int DetalleVentaId { get; set; }

    [Column("venta_detalle")]
    public int VentaId { get; set; }

    [Column("producto_detalle")]
    public int ProductoId { get; set; }

    [Range(1, int.MaxValue)]
    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio_total", TypeName = "decimal(10,2)")]
    public decimal PrecioTotal { get; set; }

    [Column("detalle_usuario")]
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(VentaId))]
    public Venta? Venta { get; set; }

    [ForeignKey(nameof(ProductoId))]
    public Producto? Producto { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }
=======
    public class DetalleVenta
    {
    }
>>>>>>> 2b0e932886bcd267f7e80a12d66f934c4c776b86
}
