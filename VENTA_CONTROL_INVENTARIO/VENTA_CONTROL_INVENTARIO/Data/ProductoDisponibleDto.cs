namespace VENTA_CONTROL_INVENTARIO.Data;

public sealed record ProductoDisponibleDto(
    int ProductoId,
    string Codigo,
    string Nombre,
    string Categoria,
    string Marca,
    decimal Precio,
    int Stock,
    DateTime FechaRegistro);
