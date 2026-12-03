using BE;
using BLL;
using Servicios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class formDevolucion : Form, IObserver
    {
        private readonly List<Prestamo> listaPrestamos = new List<Prestamo>();
        private readonly PrestamoBLL prestamoBLL = new PrestamoBLL();
        public formDevolucion()
        {
            InitializeComponent();
        }

        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            try
            {
                listaPrestamos.Clear();
                listaPrestamos.AddRange(prestamoBLL.ConsultarHistorial(txtDniCliente.Text, "Pendiente", txtTitulo.Text, DateTime.MinValue, DateTime.MinValue));
                if (listaPrestamos.Count == 0)
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorFiltros"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDevolucion_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPrestamosPendientes.CurrentRow == null || !(dgvPrestamosPendientes.CurrentRow.DataBoundItem is Prestamo seleccionado))
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjSeleccionePrestamo"), LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Prestamo devolucion = prestamoBLL.RetornarPrestamo(seleccionado.NroPrestamo);

                decimal multaEstimada = prestamoBLL.CalcularMultaPrestamo(devolucion);
                if (multaEstimada > 0)
                {
                    int dias = prestamoBLL.CalcularDiasAtraso(devolucion);
                    string mensaje = string.Format(LanguageManager.Instance.GetTraduction("msjDevolucionAtrasada"), dias, multaEstimada.ToString("N2"));
                    if (MessageBox.Show(mensaje, LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                        return;
                }

                decimal multa = prestamoBLL.RegistrarDevolucion(devolucion);
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjDevolucionExitosa"), LanguageManager.Instance.GetTraduction("Prestamo"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                GenerarConstancia(devolucion, multa);
                CargarPendientes(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorDevolucion") + " " + ex.Message, LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GenerarConstancia(Prestamo devolucion, decimal multa)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Archivo PDF (*.pdf)|*.pdf",
                    FileName = $"Constancia_Devolucion_{devolucion.NroPrestamo}.pdf"
                })
                {
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ComprobanteService.GenerarConstanciaDevolucion(devolucion, multa, prestamoBLL.CalcularDiasAtraso(devolucion),
                            SessionManager.Instance.UsuarioActual().DNI, saveFileDialog.FileName);
                        MessageBox.Show(LanguageManager.Instance.GetTraduction("msjComprobanteExitoso"), LanguageManager.Instance.GetTraduction("Exito"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        System.Diagnostics.Process.Start(saveFileDialog.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void formDevolucion_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            Actualizar(LanguageManager.Instance);
            CargarPendientes(true);
        }

        private void CargarPendientes(bool avisarSiVacio)
        {
            listaPrestamos.Clear();
            listaPrestamos.AddRange(prestamoBLL.ListarPrestamosPendientes());
            if (avisarSiVacio && listaPrestamos.Count == 0)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjNoHayPrestamosPendientes"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            dgvPrestamosPendientes.DataSource = null;
            dgvPrestamosPendientes.DataSource = listaPrestamos;
            dgvPrestamosPendientes.ClearSelection();
            dgvPrestamosPendientes.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Menu menu = new Menu();
            menu.Show();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtTitulo.Text = "";
            txtDniCliente.Text = "";
            CargarPendientes(false);
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            btnConfirmarDevolucion.Text = LanguageManager.Instance.GetTraduction("btnConfirmarDevolucion");
            lblTituloPrestamosPendientes.Text = LanguageManager.Instance.GetTraduction("lblTituloPrestamosPendientes");
            lblDNICliente.Text = LanguageManager.Instance.GetTraduction("lblDNICliente");
            btnVolver.Text = LanguageManager.Instance.GetTraduction("btnVolver");
            btnAplicarFiltro.Text = LanguageManager.Instance.GetTraduction("btnAplicarFiltro");
            lblTitulo.Text = LanguageManager.Instance.GetTraduction("lblTituloLibro");
        }
    }
}
