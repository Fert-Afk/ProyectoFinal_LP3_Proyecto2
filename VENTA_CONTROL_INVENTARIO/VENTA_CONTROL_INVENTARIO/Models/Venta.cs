using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("venta")]
public class Venta
{

    [Key]
    [Column("id_venta")]
    public int VentaId { get; set; }

    [Column("cliente_venta")]
    public int ClienteId { get; set; }

    [Column("usuario_venta")]
    public int UsuarioId { get; set; }

    [Column("fecha_venta")]
    public DateTime FechaVenta { get; set; }

    [Column("total_venta", TypeName = "decimal(10,2)")]
    public decimal TotalVenta { get; set; }

    [ForeignKey(nameof(ClienteId))]
    public Cliente? Cliente { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();



}
