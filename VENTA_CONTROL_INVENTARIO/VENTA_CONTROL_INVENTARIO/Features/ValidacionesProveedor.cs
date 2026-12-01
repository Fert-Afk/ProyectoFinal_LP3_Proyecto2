using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Features;

public static class ValidacionesProveedor
{
    public static IReadOnlyDictionary<string, string> ValidarRegistroProveedor(
        string? nombre,
        string? telefono,
        string? direccion)
    {
        var errores = new Dictionary<string, string>();
        var nombreNormalizado = nombre?.Trim();
        var telefonoNormalizado = telefono?.Trim();
        var direccionNormalizada = direccion?.Trim();

        if (string.IsNullOrWhiteSpace(nombreNormalizado))
        {
            errores[nameof(Proveedor.Nombre)] = "El nombre del proveedor es obligatorio.";
        }
        else if (nombreNormalizado.Length > 100)
        {
            errores[nameof(Proveedor.Nombre)] = "El nombre del proveedor no puede superar los 100 caracteres.";
        }

        if (telefonoNormalizado?.Length > 30)
        {
            errores[nameof(Proveedor.Telefono)] = "El teléfono no puede superar los 30 caracteres.";
        }

        if (direccionNormalizada?.Length > 250)
        {
            errores[nameof(Proveedor.Direccion)] = "La dirección no puede superar los 250 caracteres.";
        }

        return errores;
    }
}
