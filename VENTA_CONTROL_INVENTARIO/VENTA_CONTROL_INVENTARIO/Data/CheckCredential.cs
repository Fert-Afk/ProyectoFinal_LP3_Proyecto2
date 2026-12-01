using Microsoft.EntityFrameworkCore;
using VENTA_CONTROL_INVENTARIO.Features;
using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Data
{
    public class CheckCredential
    {
        private readonly InventoryDBContext _dbContext;

        public CheckCredential(InventoryDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Usuario?> ValidarCredencialesAsync(
            string alias,
            string dni,
            CancellationToken cancellationToken = default)
        {
            var errores = UserValidations.ValidarInicioSesion(alias, dni);
            if (errores.Count > 0)
            {
                throw new ArgumentException(string.Join(" ", errores.Values));
            }

            var aliasNormalizado = alias.Trim();
            var dniNormalizado = dni.Trim();

            return _dbContext.Usuarios
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    usuario => usuario.Alias == aliasNormalizado && usuario.Dni == dniNormalizado,
                    cancellationToken);
        }
    }
}
