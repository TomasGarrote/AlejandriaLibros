using BE;
using DAL;
using Servicios;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL
{
    public class ClienteBLL
    {
        private readonly ClienteDAL clienteDAL = new ClienteDAL();
        private readonly BitacoraBLL _bitacoraBLL = new BitacoraBLL();

        private readonly DigitoVerificadorBLL _digitoVerificadorBLL = new DigitoVerificadorBLL();

        public List<Cliente> ListarClientes()
        {
            return clienteDAL.ListarClientes();
        }
        public Cliente RetornarCliente(string dni)
        {
            return clienteDAL.RetornarCliente(dni);
        }

        public void CrearCliente(Cliente cliente)
        {
            string usuario = UsuarioActual();
            Cliente existente = clienteDAL.RetornarCliente(cliente.DNI.ToString());

            if (existente != null && existente.Activo == 1)
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteExistente"));

            if (existente != null)
            {
                cliente.Activo = 1;
                clienteDAL.ModificarCliente(cliente, "Alta", usuario);
            }
            else
            {
                clienteDAL.RegistrarCliente(cliente, usuario);
            }

            RecalcularIntegridad();
            RegistrarEvento("Cliente creado");
        }

        public void ModificarCliente(Cliente cliente)
        {
            cliente.Activo = 1;
            clienteDAL.ModificarCliente(cliente, "Modificacion", UsuarioActual());

            RecalcularIntegridad();
            RegistrarEvento("Cliente modificado");
        }

        public void BorrarCliente(string Dni)
        {
            clienteDAL.BorrarCliente(Dni, UsuarioActual());

            RecalcularIntegridad();
            RegistrarEvento("Cliente Borrado");
        }

        public void ActivarVersionCliente(Cliente clienteActualizado, string usuarioLogueado)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuarioLogueado))
                {
                    throw new ArgumentException("El usuario logueado es obligatorio para registrar la activación.");
                }

                clienteDAL.ActualizarConContexto(clienteActualizado, "Activacion", usuarioLogueado);
                RecalcularIntegridad();
            }
            catch (Exception ex)
            {
                throw new Exception(LanguageManager.Instance.GetTraduction("ClienteActivarError") + " " + ex.Message, ex);
            }
        }

        private void RecalcularIntegridad()
        {
            _digitoVerificadorBLL.RecalcularDVH_Cliente();
            _digitoVerificadorBLL.RecalcularDVV_Cliente();
            _digitoVerificadorBLL.RecalcularDVHPendientes_ClienteHistorial();
            _digitoVerificadorBLL.RecalcularDVV_ClienteHistorial();
        }

        private string UsuarioActual()
        {
            return SessionManager.Instance.UsuarioActual().Username;
        }

        private void RegistrarEvento(string evento)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.Login = UsuarioActual();
            bitacora.Modulo = "Cliente";
            bitacora.Evento = evento;
            bitacora.Criticidad = 1;
            _bitacoraBLL.RegistrarEvento(bitacora);
        }
    }
}
