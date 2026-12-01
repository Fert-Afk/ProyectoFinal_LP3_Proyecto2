using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models
{
        [Table("producto")]
        public class Producto
        {
            [Key]
            [Column("id_producto")]
            public int ProductoId { get; set; }

            [Required]
            [Column("codigo")]
            public string Codigo { get; set; } = string.Empty;

            [Required]
            [MaxLength(100)]
            [Column("nombre")]
            public string Nombre { get; set; } = string.Empty;

            [Column("precio", TypeName = "decimal(10,2)")]
            public decimal Precio { get; set; }

            [Column("stock")]
            public int Stock { get; set; }

            [Column("producto_marca")]
            public int MarcaId { get; set; }

            [Column("producto_categoria")]
            public int CategoriaId { get; set; }

            [Column("producto_usuario")]
            public int UsuarioId { get; set; }

            [Column("fecha_registro")]
            public DateTime FechaRegistro { get; set; }

            [ForeignKey(nameof(MarcaId))]
            public Marca? Marca { get; set; }

            [ForeignKey(nameof(CategoriaId))]
            public Categoria? Categoria { get; set; }

            [ForeignKey(nameof(UsuarioId))]
            public Usuario? Usuario { get; set; }

            public ICollection<Adquisicion> Adquisiciones { get; set; } = new List<Adquisicion>();
            public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();

            public void ValidarReglasDeNegocio()
            {
                if (string.IsNullOrWhiteSpace(Nombre) || Nombre.Length < 3)
                {
                    throw new InvalidOperationException("El nombre del producto debe contener al menos 3 caracteres.");
                }

                if (Precio <= 0)
                {
                    throw new InvalidOperationException("El precio debe ser mayor a cero.");
                }

                if (Stock < 0)
                {
                    throw new InvalidOperationException("El stock no puede ser negativo.");
                }
            }
        }
    
    
}
