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
    public partial class formPrestamo : Form, IObserver
    {
        private readonly List<Libro> catalogo = new List<Libro>();
        private readonly PrestamoBLL prestamoBLL = new PrestamoBLL();
        private readonly LibroBLL libroBLL = new LibroBLL();

        private DateTime fechaProgramada;
        private int DNI_Cli;
        private bool actualizandoFecha;

        public formPrestamo()
        {
            InitializeComponent();
        }

        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            catalogo.Clear();
            catalogo.AddRange(libroBLL.ListarLibrosPorFiltro(cmbCategoria.Text, cmbAutor.Text, txtTitulo.Text, null, null));
            if (catalogo.Count == 0)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorFiltros"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefrescarGrilla();
        }

        private void btnConfirmarPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                if (DNI_Cli <= 0)
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorPrestamoSinCliente"), LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvCatalogo.CurrentRow == null || !(dgvCatalogo.CurrentRow.DataBoundItem is Libro libroSel))
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjSeleccioneLibro"), LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (fechaProgramada == default(DateTime))
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjCampoFechaVacio"), LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Prestamo prestamo = new Prestamo
                {
                    Estado = "Pendiente",
                    CodigoInterno = libroSel.CodigoInterno.ToString(),
                    Titulo = libroSel.Titulo,
                    FechaProgramada = fechaProgramada,
                    FechaEmision = DateTime.Now,
                    Dni_Cliente = DNI_Cli,
                    Dni_Usuario = Convert.ToInt32(SessionManager.Instance.UsuarioActual().DNI)
                };

                prestamoBLL.RegistrarPrestamo(prestamo);

                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjPrestamoExitoso"), LanguageManager.Instance.GetTraduction("Prestamo"),
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                GenerarComprobante(prestamo);

                catalogo.Clear();
                catalogo.AddRange(libroBLL.ListarDisponibles());
                RefrescarGrilla();
                ReiniciarFecha();
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorPrestamoRegistro") + " " + ex.Message, LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GenerarComprobante(Prestamo prestamo)
        {
            try
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Archivo PDF (*.pdf)|*.pdf",
                    FileName = $"Comprobante_Prestamo_{prestamo.NroPrestamo}.pdf"
                })
                {
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        ComprobanteService.GenerarComprobantePrestamo(prestamo, saveFileDialog.FileName);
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

        private void dtpFechaProgramada_ValueChanged(object sender, EventArgs e)
        {
            if (actualizandoFecha) return;

            if (dtpFechaProgramada.Value.Date <= DateTime.Today)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorPrestamoFechaProgramada"), LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fechaProgramada = default(DateTime);
                return;
            }

            cmbDiasProgramados.Enabled = false;
            fechaProgramada = dtpFechaProgramada.Value.Date;
        }

        private void cmbDiasProgramados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (actualizandoFecha || cmbDiasProgramados.SelectedItem == null) return;

            try
            {
                fechaProgramada = prestamoBLL.CalcularFechaDevolucion(Convert.ToInt32(cmbDiasProgramados.SelectedItem));
                actualizandoFecha = true;
                dtpFechaProgramada.Value = fechaProgramada;
                actualizandoFecha = false;
                dtpFechaProgramada.Enabled = false;
            }
            catch (Exception ex)
            {
                actualizandoFecha = false;
                MessageBox.Show(ex.Message, LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void formPrestamo_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            Actualizar(LanguageManager.Instance);

            for (int i = 1; i <= 31; i++)
            {
                cmbDiasProgramados.Items.Add(i);
            }
            actualizandoFecha = true;
            dtpFechaProgramada.MinDate = DateTime.Today.AddDays(1);
            dtpFechaProgramada.Value = DateTime.Today.AddDays(1);
            actualizandoFecha = false;

            using (var selectorClientes = new formCarritoClientes())
            {
                if (selectorClientes.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(selectorClientes.DniSeleccionado))
                {
                    VolverAlMenuDiferido();
                    return;
                }
                DNI_Cli = Convert.ToInt32(selectorClientes.DniSeleccionado);
            }

            decimal multa = prestamoBLL.ValidarHabilitacionCliente(DNI_Cli);
            if (multa > 0)
            {
                MessageBox.Show($"{LanguageManager.Instance.GetTraduction("msjErrorPrestamoClienteInhabilitado")} {multa:N2}\n{LanguageManager.Instance.GetTraduction("msjDebeDevolverVencidos")}",
                    LanguageManager.Instance.GetTraduction("Prestamo"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                VolverAlMenuDiferido();
                return;
            }

            catalogo.Clear();
            catalogo.AddRange(libroBLL.ListarDisponibles());
            if (catalogo.Count == 0)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjNoHayEjemplares"), LanguageManager.Instance.GetTraduction("Error"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            dgvCatalogo.DataSource = null;
            dgvCatalogo.DataSource = catalogo;
            dgvCatalogo.ClearSelection();
            dgvCatalogo.Refresh();
        }

        private void VolverAlMenuDiferido()
        {
            BeginInvoke(new Action(() =>
            {
                this.Close();
                Menu menu = new Menu();
                menu.Show();
            }));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            Menu menu = new Menu();
            menu.Show();
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblTituloLibro.Text = LanguageManager.Instance.GetTraduction("lblTituloLibro");
            lblAutorLibro.Text = LanguageManager.Instance.GetTraduction("lblAutorLibro");
            lblCategoriaLibro.Text = LanguageManager.Instance.GetTraduction("lblCategoriaLibro");
            btnVolver.Text = LanguageManager.Instance.GetTraduction("btnVolver");
            btnAplicarFiltro.Text = LanguageManager.Instance.GetTraduction("btnAplicarFiltro");
            btnConfirmarPrestamo.Text = LanguageManager.Instance.GetTraduction("btnConfirmarPrestamo");
            lblFecha.Text = LanguageManager.Instance.GetTraduction("lblFecha");
            lblDias.Text = LanguageManager.Instance.GetTraduction("lblDias");
            lblTituloLibrosPrestamo.Text = LanguageManager.Instance.GetTraduction("lblTituloLibrosPrestamo");
        }

        private void btnReiniciarFechaProgramada_Click(object sender, EventArgs e)
        {
            ReiniciarFecha();
        }

        private void ReiniciarFecha()
        {
            actualizandoFecha = true;
            cmbDiasProgramados.SelectedIndex = -1;
            cmbDiasProgramados.Enabled = true;
            dtpFechaProgramada.Value = DateTime.Today.AddDays(1);
            dtpFechaProgramada.Enabled = true;
            actualizandoFecha = false;
            fechaProgramada = default(DateTime);
        }
    }
}
