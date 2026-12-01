using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Features;

public static class ValidacionesProducto
{
    public static IReadOnlyDictionary<string, string> ValidarRegistroProducto(Producto? producto)
    {
        var errores = new Dictionary<string, string>();

        if (producto is null)
        {
            errores[nameof(producto)] = "Los datos del producto son obligatorios.";
            return errores;
        }

        if (string.IsNullOrWhiteSpace(producto.Codigo))
        {
            errores[nameof(Producto.Codigo)] = "El código del producto es obligatorio.";
        }

        if (string.IsNullOrWhiteSpace(producto.Nombre))
        {
            errores[nameof(Producto.Nombre)] = "El nombre del producto es obligatorio.";
        }
        else if (producto.Nombre.Trim().Length < 3)
        {
            errores[nameof(Producto.Nombre)] = "El nombre del producto debe contener al menos 3 caracteres.";
        }
        else if (producto.Nombre.Trim().Length > 100)
        {
            errores[nameof(Producto.Nombre)] = "El nombre del producto no puede superar los 100 caracteres.";
        }

        if (producto.Precio <= 0)
        {
            errores[nameof(Producto.Precio)] = "El precio debe ser mayor a cero.";
        }

        if (producto.Stock < 0)
        {
            errores[nameof(Producto.Stock)] = "El stock no puede ser negativo.";
        }

        if (producto.MarcaId <= 0)
        {
            errores[nameof(Producto.MarcaId)] = "Debe seleccionar una marca válida.";
        }

        if (producto.CategoriaId <= 0)
        {
            errores[nameof(Producto.CategoriaId)] = "Debe seleccionar una categoría válida.";
        }

        if (producto.UsuarioId <= 0)
        {
            errores[nameof(Producto.UsuarioId)] = "El usuario que registra el producto no es válido.";
        }

        return errores;
    }
}
