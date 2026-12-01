using Microsoft.EntityFrameworkCore;
using VENTA_CONTROL_INVENTARIO.Features;
using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Data
{
    public class Queries
    {
        private readonly InventoryDBContext _dbContext;

        public Queries(InventoryDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<List<ProductoDisponibleDto>> ObtenerProductosDisponiblesAsync(
            CancellationToken cancellationToken = default)
        {
            return _dbContext.Productos
                .AsNoTracking()
                .Where(producto => producto.Stock > 0)
                .OrderBy(producto => producto.Nombre)
                .Select(producto => new ProductoDisponibleDto(
                    producto.ProductoId,
                    producto.Codigo,
                    producto.Nombre,
                    producto.Categoria!.Nombre,
                    producto.Marca!.Nombre,
                    producto.Precio,
                    producto.Stock,
                    producto.FechaRegistro))
                .ToListAsync(cancellationToken);
        }

        public Task<List<ClienteComboDto>> BuscarClientesAsync(
            string? termino,
            CancellationToken cancellationToken = default)
        {
            var clientes = _dbContext.Clientes.AsNoTracking();
            var terminoNormalizado = termino?.Trim();

            if (!string.IsNullOrWhiteSpace(terminoNormalizado))
            {
                clientes = clientes.Where(cliente =>
                    cliente.Nombre.Contains(terminoNormalizado) ||
                    cliente.Apellido.Contains(terminoNormalizado) ||
                    (cliente.Nombre + " " + cliente.Apellido).Contains(terminoNormalizado));
            }

            return clientes
                .OrderBy(cliente => cliente.Apellido)
                .ThenBy(cliente => cliente.Nombre)
                .Select(cliente => new ClienteComboDto(
                    cliente.ClienteId,
                    cliente.Nombre,
                    cliente.Apellido))
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyDictionary<string, string>> RegistrarClienteAsync(
            string? nombre,
            string? apellido,
            string? sexo,
            int usuarioId,
            CancellationToken cancellationToken = default)
        {
            var errores = ClientValidations.ValidarRegistroCliente(nombre, apellido, sexo).ToDictionary();
            if (errores.Count > 0)
            {
                return errores;
            }

            var nombreNormalizado = nombre!.Trim();
            var apellidoNormalizado = apellido!.Trim();
            var sexoNormalizado = sexo!.Trim();

            if (usuarioId <= 0 || !await _dbContext.Usuarios.AnyAsync(
                    usuario => usuario.UsuarioId == usuarioId,
                    cancellationToken))
            {
                errores[nameof(Cliente.UsuarioId)] = "El usuario que registra al cliente no es válido.";
            }

            if (errores.Count > 0)
            {
                return errores;
            }

            var cliente = new Cliente
            {
                Nombre = nombreNormalizado!,
                Apellido = apellidoNormalizado!,
                Sexo = sexoNormalizado,
                UsuarioId = usuarioId
            };

            _dbContext.Clientes.Add(cliente);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return errores;
        }

        public async Task<IReadOnlyDictionary<string, string>> ActualizarProductoAsync(
            int productoId,
            Producto? datosActualizados,
            CancellationToken cancellationToken = default)
        {
            var errores = new Dictionary<string, string>();
            if (productoId <= 0)
            {
                errores[nameof(Producto.ProductoId)] = "El producto seleccionado no es válido.";
                return errores;
            }

            if (datosActualizados is null)
            {
                errores[nameof(datosActualizados)] = "Los datos del producto son obligatorios.";
                return errores;
            }

            var producto = await _dbContext.Productos
                .SingleOrDefaultAsync(item => item.ProductoId == productoId, cancellationToken);

            if (producto is null)
            {
                errores[nameof(Producto.ProductoId)] = "No se encontró el producto que deseas editar.";
                return errores;
            }

            var productoValidar = new Producto
            {
                Codigo = producto.Codigo,
                Nombre = datosActualizados.Nombre,
                Precio = datosActualizados.Precio,
                Stock = datosActualizados.Stock,
                MarcaId = datosActualizados.MarcaId,
                CategoriaId = datosActualizados.CategoriaId,
                UsuarioId = producto.UsuarioId
            };

            errores = ValidacionesProducto.ValidarRegistroProducto(productoValidar).ToDictionary();
            if (errores.Count > 0)
            {
                return errores;
            }

            if (!await _dbContext.Marcas.AnyAsync(
                    marca => marca.MarcaId == datosActualizados.MarcaId,
                    cancellationToken))
            {
                errores[nameof(Producto.MarcaId)] = "La marca seleccionada no existe.";
            }

            if (!await _dbContext.Categorias.AnyAsync(
                    categoria => categoria.CategoriaId == datosActualizados.CategoriaId,
                    cancellationToken))
            {
                errores[nameof(Producto.CategoriaId)] = "La categoría seleccionada no existe.";
            }

            if (errores.Count > 0)
            {
                return errores;
            }

            producto.Nombre = datosActualizados.Nombre.Trim();
            producto.Precio = datosActualizados.Precio;
            producto.Stock = datosActualizados.Stock;
            producto.MarcaId = datosActualizados.MarcaId;
            producto.CategoriaId = datosActualizados.CategoriaId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return errores;
        }
    }
}
