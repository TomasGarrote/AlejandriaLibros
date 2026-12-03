using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BE;
using DAL;
using Servicios;

namespace BLL
{
    public class PrestamoBLL
    {
        public const decimal MULTA_DIARIA = 10m;

        private readonly LibroBLL libroBLL = new LibroBLL();
        private readonly PrestamosDAL _prestamosDAL = new PrestamosDAL();
        private readonly BitacoraBLL _bitacoraBLL = new BitacoraBLL();
        private readonly DigitoVerificadorBLL _digitoVerificadorBLL = new DigitoVerificadorBLL();

        public DateTime CalcularFechaDevolucion(int dias)
        {
            if (dias <= 0)
                throw new Exception(LanguageManager.Instance.GetTraduction("msjErrorPrestamoDiasInvalidos"));

            return DateTime.Today.AddDays(dias);
        }

        public decimal CalcularMultaMora(DateTime fechaProgramada, DateTime fechaReferencia)
        {
            int diasAtraso = (fechaReferencia.Date - fechaProgramada.Date).Days;
            return diasAtraso > 0 ? diasAtraso * MULTA_DIARIA : 0m;
        }

        public int CalcularDiasAtraso(Prestamo prestamo)
        {
            DateTime referencia = prestamo.FechaDevolucionReal ?? DateTime.Now;
            int dias = (referencia.Date - prestamo.FechaProgramada.Date).Days;
            return dias > 0 ? dias : 0;
        }

        public decimal CalcularMultaPrestamo(Prestamo prestamo)
        {
            return CalcularMultaMora(prestamo.FechaProgramada, prestamo.FechaDevolucionReal ?? DateTime.Now);
        }

        public int RegistrarPrestamo(Prestamo prestamo)
        {
            if (prestamo.Dni_Cliente <= 0)
                throw new Exception(LanguageManager.Instance.GetTraduction("msjErrorPrestamoSinCliente"));
            if (prestamo.FechaProgramada.Date <= DateTime.Today)
                throw new Exception(LanguageManager.Instance.GetTraduction("msjErrorPrestamoFechaProgramada"));

            decimal multaPendiente = ValidarHabilitacionCliente(prestamo.Dni_Cliente);
            if (multaPendiente > 0)
                throw new Exception($"{LanguageManager.Instance.GetTraduction("msjErrorPrestamoClienteInhabilitado")} {multaPendiente:N2}");

            int codigoInterno = Convert.ToInt32(prestamo.CodigoInterno);
            if (libroBLL.ConsultarStock(codigoInterno) < 1)
                throw new Exception(LanguageManager.Instance.GetTraduction("msjNoHayEjemplares"));

            prestamo.Estado = "Pendiente";
            int nroPrestamo = _prestamosDAL.RegistrarPrestamo(prestamo);
            prestamo.NroPrestamo = nroPrestamo;
            libroBLL.DescontarStock(codigoInterno, 1);

            _digitoVerificadorBLL.RecalcularDVH_Prestamo();
            _digitoVerificadorBLL.RecalcularDVV_Prestamo();
            _digitoVerificadorBLL.RecalcularDVH_Libro();
            _digitoVerificadorBLL.RecalcularDVV_Libro();

            Bitacora bitacora = new Bitacora();
            bitacora.Login = SessionManager.Instance.UsuarioActual().Username;
            bitacora.Modulo = "Prestamo";
            bitacora.Evento = $"Prestamo {nroPrestamo} registrado";
            bitacora.Criticidad = 1;
            _bitacoraBLL.RegistrarEvento(bitacora);

            return nroPrestamo;
        }

       public decimal RegistrarDevolucion(Prestamo prestamo)
        {
            if (prestamo == null || prestamo.Estado != "Pendiente")
                throw new Exception(LanguageManager.Instance.GetTraduction("msjErrorDevolucionNoPendiente"));

            prestamo.FechaDevolucionReal = DateTime.Now;
            decimal multa = CalcularMultaPrestamo(prestamo);
            prestamo.Estado = "Terminado";

            _prestamosDAL.RegistrarDevolucion(prestamo);
            libroBLL.SumarStock(Convert.ToInt32(prestamo.CodigoInterno), 1);

            _digitoVerificadorBLL.RecalcularDVH_Prestamo();
            _digitoVerificadorBLL.RecalcularDVV_Prestamo();
            _digitoVerificadorBLL.RecalcularDVH_Libro();
            _digitoVerificadorBLL.RecalcularDVV_Libro();

            Bitacora bitacora = new Bitacora();
            bitacora.Login = SessionManager.Instance.UsuarioActual().Username;
            bitacora.Modulo = "Prestamo";
            bitacora.Evento = multa > 0
                ? $"Devolución atrasada del prestamo {prestamo.NroPrestamo}. Multa: {multa:N2}"
                : $"Devolución registrada del prestamo {prestamo.NroPrestamo}";
            bitacora.Criticidad = multa > 0 ? 2 : 1;
            _bitacoraBLL.RegistrarEvento(bitacora);

            return multa;
        }

        public List<Prestamo> ConsultarHistorial(string dniCliente, string estado, string titulo, DateTime fechaDesde, DateTime fechaHasta)
        {
            if (fechaDesde > fechaHasta)
                throw new Exception(LanguageManager.Instance.GetTraduction("msjErrorPrestamoFechaDesdeMayor"));

            if (!string.IsNullOrWhiteSpace(dniCliente) && !int.TryParse(dniCliente.Trim(), out _))
                throw new Exception(LanguageManager.Instance.GetTraduction("ErrorValidacionDNI"));

            return _prestamosDAL.ListarPrestamos(dniCliente?.Trim(), estado, titulo, fechaDesde, fechaHasta);
        }

        public Prestamo RetornarPrestamo(int nroPrestamo)
        {
            return _prestamosDAL.RetornarPrestamo(nroPrestamo);
        }

        public decimal ValidarHabilitacionCliente(int dniCliente)
        {
            return ListarPrestamosVencidos(dniCliente).Sum(p => CalcularMultaPrestamo(p));
        }

        public List<Prestamo> ListarPrestamosVencidos(int dniCliente)
        {
            return _prestamosDAL.ListarPrestamosActivosCliente(dniCliente)
                .Where(p => p.FechaProgramada.Date < DateTime.Today)
                .ToList();
        }

        public List<Prestamo> ListarPrestamosCliente(int dniCliente)
        {
            return _prestamosDAL.ListarPrestamosCliente(dniCliente);
        }

        public List<Prestamo> ListarPrestamosPendientes()
        {
            return _prestamosDAL.ListarPrestamosPendientes("Pendiente");
        }

        public object[] ListarEstados()
        {
            return _prestamosDAL.ListarEstados();
        }

        public List<Prestamo> ListarTodosLosPrestamos()
        {
            return _prestamosDAL.ListarTodosLosPrestamos();
        }
    }
}
