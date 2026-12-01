namespace VENTA_CONTROL_INVENTARIO.Data;

public sealed record ClienteComboDto(
    int ClienteId,
    string Nombre,
    string Apellido)
{
    public string NombreCompleto => $"{Nombre} {Apellido}";
}
