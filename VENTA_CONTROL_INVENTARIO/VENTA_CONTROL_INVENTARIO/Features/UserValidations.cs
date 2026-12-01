using System.ComponentModel.DataAnnotations;
using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Features
{
    public static class UserValidations
    {
        public static IReadOnlyDictionary<string, string> ValidarInicioSesion(
            string? alias,
            string? dni)
        {
            var errores = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(alias))
            {
                errores[nameof(alias)] = "El alias es obligatorio.";
            }
            else if (alias.Length > 50)
            {
                errores[nameof(alias)] = "El alias no puede superar los 50 caracteres.";
            }

            if (string.IsNullOrWhiteSpace(dni))
            {
                errores[nameof(dni)] = "El DNI es obligatorio.";
            }
            else if (dni.Length != 8 || dni.Any(digito => digito < '0' || digito > '9'))
            {
                errores[nameof(dni)] = "El DNI debe contener exactamente 8 dígitos.";
            }

            return errores;
        }

        public static IReadOnlyDictionary<string, string> ValidarRegistroUsuario(Usuario? usuario)
        {
            var errores = new Dictionary<string, string>();

            if (usuario is null)
            {
                errores[nameof(usuario)] = "Los datos del usuario son obligatorios.";
                return errores;
            }

            ValidarTextoObligatorio(usuario.Nombre, nameof(Usuario.Nombre), "nombre", errores);
            ValidarTextoObligatorio(usuario.Apellido, nameof(Usuario.Apellido), "apellido", errores);
            ValidarTextoObligatorio(usuario.Alias, nameof(Usuario.Alias), "alias", errores);

            if (usuario.Nombre.Length > 50)
            {
                errores[nameof(Usuario.Nombre)] = "El nombre no puede superar los 50 caracteres.";
            }

            if (usuario.Apellido.Length > 50)
            {
                errores[nameof(Usuario.Apellido)] = "El apellido no puede superar los 50 caracteres.";
            }

            if (usuario.Alias.Length > 50)
            {
                errores[nameof(Usuario.Alias)] = "El alias no puede superar los 50 caracteres.";
            }

            if (string.IsNullOrWhiteSpace(usuario.Dni))
            {
                errores[nameof(Usuario.Dni)] = "El DNI es obligatorio.";
            }
            else if (usuario.Dni.Length != 8 || usuario.Dni.Any(digito => digito < '0' || digito > '9'))
            {
                errores[nameof(Usuario.Dni)] = "El DNI debe contener exactamente 8 dígitos.";
            }

            if (string.IsNullOrWhiteSpace(usuario.Sexo))
            {
                errores[nameof(Usuario.Sexo)] = "Debe seleccionar un sexo.";
            }

            var resultados = new List<ValidationResult>();
            var contexto = new ValidationContext(usuario);
            Validator.TryValidateObject(usuario, contexto, resultados, validateAllProperties: true);

            foreach (var resultado in resultados)
            {
                var nombrePropiedad = resultado.MemberNames.FirstOrDefault() ?? nameof(usuario);
                errores.TryAdd(nombrePropiedad, resultado.ErrorMessage ?? "El valor ingresado no es válido.");
            }

            return errores;
        }

        private static void ValidarTextoObligatorio(
            string? valor,
            string nombrePropiedad,
            string nombreCampo,
            IDictionary<string, string> errores)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                errores[nombrePropiedad] = $"El {nombreCampo} es obligatorio.";
            }
        }
    }
}
