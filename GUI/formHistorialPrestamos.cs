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
    public partial class formHistorialPrestamos : Form, IObserver
    {
        private readonly List<Prestamo> listaPrestamos = new List<Prestamo>();
        private readonly PrestamoBLL prestamoBLL = new PrestamoBLL();
        public formHistorialPrestamos()
        {
            InitializeComponent();
        }

        private void formHistorialPrestamos_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            Actualizar(LanguageManager.Instance);

            dtpDesde.ShowCheckBox = true;
            dtpHasta.ShowCheckBox = true;
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;

            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(prestamoBLL.ListarEstados());
            listaPrestamos.Clear();
            listaPrestamos.AddRange(prestamoBLL.ListarTodosLosPrestamos());
            if (listaPrestamos.Count == 0)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjNoHayPrestamos"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefrescarGrilla();
        }

        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime desde = DateTime.MinValue;
                DateTime hasta = DateTime.MinValue;

                if (dtpDesde.Checked != dtpHasta.Checked)
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorRangoFechasIncompleto"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (dtpDesde.Checked && dtpHasta.Checked)
                {
                    desde = dtpDesde.Value.Date;
                    hasta = dtpHasta.Value.Date;
                    if (desde > hasta)
                    {
                        MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorFechas"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                listaPrestamos.Clear();
                listaPrestamos.AddRange(prestamoBLL.ConsultarHistorial(txtDni.Text, cmbEstado.Text, txtTitulo.Text, desde, hasta));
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

        private void RefrescarGrilla()
        {
            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = listaPrestamos;
            dgvPrestamos.ClearSelection();
            dgvPrestamos.Refresh();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
            Menu menu = new Menu();
            menu.Show();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtTitulo.Text = "";
            txtDni.Text = "";
            cmbEstado.SelectedIndex = -1;
            cmbEstado.Text = "";
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            dtpDesde.Checked = false;
            dtpHasta.Checked = false;

            listaPrestamos.Clear();
            listaPrestamos.AddRange(prestamoBLL.ListarTodosLosPrestamos());
            RefrescarGrilla();
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblPrestamos.Text = LanguageManager.Instance.GetTraduction("lblPrestamos");
            lblDesdeFecha.Text = LanguageManager.Instance.GetTraduction("lblDesdeFecha");
            lblHastaFecha.Text = LanguageManager.Instance.GetTraduction("lblHastaFecha");
            lblEstado.Text = LanguageManager.Instance.GetTraduction("lblEstado");
            btnVolver.Text = LanguageManager.Instance.GetTraduction("btnVolver");
            lblTituloLibro.Text = LanguageManager.Instance.GetTraduction("lblTituloLibro");
            btnAplicarFiltro.Text = LanguageManager.Instance.GetTraduction("btnAplicarFiltro");
        }
    }
}
