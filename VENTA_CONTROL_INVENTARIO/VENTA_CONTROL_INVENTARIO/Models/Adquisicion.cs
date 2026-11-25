using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("adquisicion")]
public class Adquisicion
{
    [Column("id_producto")]
    public int ProductoId { get; set; }

    [Column("id_proveedor")]
    public int ProveedorId { get; set; }

    [Range(1, int.MaxValue)]
    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("fecha_adquisicion")]
    public DateTime FechaAdquisicion { get; set; }

    [Column("fecha_entrega")]
    public DateTime? FechaEntrega { get; set; }

    [Column("adquisicion_usuario")]
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    [ForeignKey(nameof(ProductoId))]
    public Producto? Producto { get; set; }

    [ForeignKey(nameof(ProveedorId))]
    public Proveedor? Proveedor { get; set; }
}
