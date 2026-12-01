using Microsoft.EntityFrameworkCore;
using VENTA_CONTROL_INVENTARIO.Features;
using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Data
{
    public class UserRegistration
    {
        private readonly InventoryDBContext _dbContext;

        public UserRegistration(InventoryDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyDictionary<string, string>> RegistrarAsync(
            Usuario? usuario,
            CancellationToken cancellationToken = default)
        {
            var errores = UserValidations.ValidarRegistroUsuario(usuario).ToDictionary();

            if (usuario is null || errores.Count > 0)
            {
                return errores;
            }

            var alias = usuario.Alias.Trim();
            var dni = usuario.Dni!.Trim();

            if (await _dbContext.Usuarios.AnyAsync(
                    existente => existente.Alias == alias,
                    cancellationToken))
            {
                errores[nameof(Usuario.Alias)] = "Ese alias ya está registrado.";
            }

            if (await _dbContext.Usuarios.AnyAsync(
                    existente => existente.Dni == dni,
                    cancellationToken))
            {
                errores[nameof(Usuario.Dni)] = "Ese DNI ya está registrado.";
            }

            if (errores.Count > 0)
            {
                return errores;
            }

            usuario.Alias = alias;
            usuario.Dni = dni;

            _dbContext.Usuarios.Add(usuario);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return errores;
        }
    }
}
