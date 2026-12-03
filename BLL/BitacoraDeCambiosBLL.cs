using BE;
using DAL;
using Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BLL
{
    public class BitacoraDeCambiosBLL
    {
        private readonly ClienteHistorialDAL _dal;
        private readonly ClienteBLL _clienteBLL;
        private readonly DigitoVerificadorBLL _digitoVerificadorBLL;
        private readonly BitacoraBLL _bitacoraBLL;

        public BitacoraDeCambiosBLL()
        {
            _dal = new ClienteHistorialDAL();
            _bitacoraBLL = new BitacoraBLL();
            _clienteBLL = new ClienteBLL();
            _digitoVerificadorBLL = new DigitoVerificadorBLL();
        }

        public List<ClienteHistorial> ListarTodoElHistorial()
        {
            try
            {
                return _dal.ListarTodoElHistorial();
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistError1") ?? "Error al listar el historial de clientes.", ex);
            }
        }
        public List<ClienteHistorial> FiltrarHistorial(int? dni, string nombre, string apellido, DateTime? desde, DateTime? hasta)
        {
            try
            {
                return _dal.FiltrarHistorial(dni, nombre, apellido, desde, hasta);
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistError2") ?? "Error al filtrar el historial de clientes.", ex);
            }
        }

        public List<ClienteHistorial> ObtenerHistorialPorCliente(int dni)
        {
            try
            {
                if (dni <= 0)
                {
                    throw new ArgumentException("El DNI ingresado no es válido.");
                }

                return _dal.ObtenerHistorialPorCliente(dni);
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistError3") ?? "Error al obtener el historial del cliente especificado.", ex);
            }
        }

        public void ActualizarDVH(int idHistorial, string dvhCalculado)
        {
            try
            {
                if (idHistorial <= 0)
                {
                    throw new ArgumentException("El ID de historial no es válido.");
                }

                _dal.ActualizarDVH(idHistorial, dvhCalculado);
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistError4") ?? "Error al actualizar el DVH del historial de clientes.", ex);
            }
        }
        public void ActivarVersionCliente(ClienteHistorial historialSeleccionado, string usuarioLogueado)
        {
            if (historialSeleccionado == null)
                throw new Exception(LanguageManager.Instance.GetTraduction("AtencionUsuarioActivarVersion"));

            ClienteHistorial version = _dal.ObtenerVersionHistorial(historialSeleccionado.IdHistorial);
            if (version == null)
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistVersionNoExiste"));

            if (version.VersionActiva)
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistVersionVigente"));

            Cliente actual = _clienteBLL.RetornarCliente(version.DNI.ToString());
            if (actual != null && actual.Activo == 1 && MismosDatos(actual, version))
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteHistSinCambios"));

            Cliente clienteActualizado = new Cliente
            {
                DNI = version.DNI,
                Nombre = version.Nombre,
                Apellido = version.Apellido,
                Email = version.Email,
                Telefono = version.Telefono,
                Activo = 1
            };

            _clienteBLL.ActivarVersionCliente(clienteActualizado, usuarioLogueado);

            Bitacora bitacora = new Bitacora();
            bitacora.Login = SessionManager.Instance.UsuarioActual().Username;
            bitacora.Modulo = "Cliente";
            bitacora.Evento = $"Activación de la versión {version.IdHistorial} del cliente {version.DNI}";
            bitacora.Criticidad = 1;
            _bitacoraBLL.RegistrarEvento(bitacora);
        }

        private static bool MismosDatos(Cliente actual, ClienteHistorial version)
        {
            return string.Equals(actual.Nombre ?? "", version.Nombre ?? "", StringComparison.Ordinal)
                && string.Equals(actual.Apellido ?? "", version.Apellido ?? "", StringComparison.Ordinal)
                && string.Equals(actual.Email ?? "", version.Email ?? "", StringComparison.Ordinal)
                && string.Equals(actual.Telefono ?? "", version.Telefono ?? "", StringComparison.Ordinal);
        }
    }
}
