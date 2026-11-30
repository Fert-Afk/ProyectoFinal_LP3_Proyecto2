using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VENTA_CONTROL_INVENTARIO.Models;

[Table("categoria")]
public class Categoria
{
<<<<<<< HEAD
    [Key]
    [Column("id_categoria")]
    public int CategoriaId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; }

    [Column("categoria_usuario")]
    public int UsuarioId { get; set; }

    [ForeignKey(nameof(UsuarioId))]
    public Usuario? Usuario { get; set; }

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
=======
    public class Categoria
    {
    }
>>>>>>> 2b0e932886bcd267f7e80a12d66f934c4c776b86
}
