using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Features;

public static class ClientValidations
{
    public static IReadOnlyDictionary<string, string> ValidarRegistroCliente(
        string? nombre,
        string? apellido,
        string? sexo)
    {
        var errores = new Dictionary<string, string>();
        var nombreNormalizado = nombre?.Trim();
        var apellidoNormalizado = apellido?.Trim();
        var sexoNormalizado = sexo?.Trim();

        if (string.IsNullOrWhiteSpace(nombreNormalizado))
        {
            errores[nameof(Cliente.Nombre)] = "El nombre es obligatorio.";
        }
        else if (nombreNormalizado.Length > 100)
        {
            errores[nameof(Cliente.Nombre)] = "El nombre no puede superar los 100 caracteres.";
        }

        if (string.IsNullOrWhiteSpace(apellidoNormalizado))
        {
            errores[nameof(Cliente.Apellido)] = "El apellido es obligatorio.";
        }
        else if (apellidoNormalizado.Length > 100)
        {
            errores[nameof(Cliente.Apellido)] = "El apellido no puede superar los 100 caracteres.";
        }

        if (string.IsNullOrWhiteSpace(sexoNormalizado))
        {
            errores[nameof(Cliente.Sexo)] = "Debe seleccionar un sexo.";
        }
        else if (sexoNormalizado.Length > 20)
        {
            errores[nameof(Cliente.Sexo)] = "El sexo no puede superar los 20 caracteres.";
        }

        return errores;
    }
}
