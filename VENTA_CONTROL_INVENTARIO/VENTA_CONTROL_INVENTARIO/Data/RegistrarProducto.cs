using Microsoft.EntityFrameworkCore;
using VENTA_CONTROL_INVENTARIO.Features;
using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Data
{
    public class RegistrarProducto
    {
        private readonly InventoryDBContext _dbContext;

        public RegistrarProducto(InventoryDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyDictionary<string, string>> RegistrarAsync(
            Producto? producto,
            CancellationToken cancellationToken = default)
        {
            var errores = ValidacionesProducto.ValidarRegistroProducto(producto).ToDictionary();
            if (producto is null || errores.Count > 0)
            {
                return errores;
            }

            var codigo = producto.Codigo.Trim();
            if (await _dbContext.Productos.AnyAsync(
                    existente => existente.Codigo == codigo,
                    cancellationToken))
            {
                errores[nameof(Producto.Codigo)] = "Ese código de producto ya está registrado.";
            }

            if (!await _dbContext.Marcas.AnyAsync(
                    marca => marca.MarcaId == producto.MarcaId,
                    cancellationToken))
            {
                errores[nameof(Producto.MarcaId)] = "La marca seleccionada no existe.";
            }

            if (!await _dbContext.Categorias.AnyAsync(
                    categoria => categoria.CategoriaId == producto.CategoriaId,
                    cancellationToken))
            {
                errores[nameof(Producto.CategoriaId)] = "La categoría seleccionada no existe.";
            }

            if (!await _dbContext.Usuarios.AnyAsync(
                    usuario => usuario.UsuarioId == producto.UsuarioId,
                    cancellationToken))
            {
                errores[nameof(Producto.UsuarioId)] = "El usuario que registra el producto no existe.";
            }

            if (errores.Count > 0)
            {
                return errores;
            }

            producto.Codigo = codigo;
            producto.Nombre = producto.Nombre.Trim();

            _dbContext.Productos.Add(producto);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return errores;
        }
    }
}
