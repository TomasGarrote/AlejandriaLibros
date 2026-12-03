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
    public partial class Menu : Form, IObserver
    {
        int posX, posY;
        bool arrastrando = false;
        public Menu()
        {
            InitializeComponent();
            customMenu();
        }
        private void customMenu()
        {
            panelAdminSubmenu.Visible = false;
            panelUsuarioSubmenu.Visible = false;
            panelMaestroSubmenu.Visible = false;

        }
        private void esconderSubmenu()
        {
            if (panelAdminSubmenu.Visible == true)
                panelAdminSubmenu.Visible = false;
            if (panelUsuarioSubmenu.Visible == true)
                panelUsuarioSubmenu.Visible = false;
            if (panelMaestroSubmenu.Visible == true)
                panelMaestroSubmenu.Visible = false;
            if (panelPrestamosSubmenu.Visible == true)
                panelPrestamosSubmenu.Visible = false;
        }
        private void mostrarSubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                esconderSubmenu();
                submenu.Visible = true;
            }
            else
                submenu.Visible = false;
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            mostrarSubmenu(panelAdminSubmenu);
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            mostrarSubmenu(panelUsuarioSubmenu);
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Menu_Load(object sender, EventArgs e)
        {
            customMenu();
            LanguageManager.Instance.AgregarObservador(this);
            Actualizar(LanguageManager.Instance);
            AplicarPermisos();
        }

        private const string PERMISO_USUARIOS = "Ver Usuarios";
        private const string PERMISO_PERFILES = "Ver Perfiles";
        private const string PERMISO_RESPALDOS = "Ver Respaldos";
        private const string PERMISO_BITACORA = "Ver Bitacora";
        private const string PERMISO_DV = "Gestionar DigitoVerificadores";
        private const string PERMISO_VENTAS = "Gestionar Ventas";
        private const string PERMISO_MAESTROS = "Gestionar Maestros";
        private const string PERMISO_BITACORA_CAMBIOS = "Ver Bitacora Cambios";
        private const string PERMISO_PRESTAMOS = "Gestionar Prestamo";

        private bool Tiene(string permiso)
        {
            return SessionManager.Instance.Logueado() && SessionManager.Instance.UsuarioActual().TienePermiso(permiso);
        }

        private void AplicarPermisos()
        {
            bool usuarios = Tiene(PERMISO_USUARIOS);
            bool perfiles = Tiene(PERMISO_PERFILES);
            bool respaldos = Tiene(PERMISO_RESPALDOS);
            bool bitacora = Tiene(PERMISO_BITACORA);
            bool digitos = Tiene(PERMISO_DV);
            bool ventas = Tiene(PERMISO_VENTAS);
            bool maestros = Tiene(PERMISO_MAESTROS);
            bool bitacoraCambios = Tiene(PERMISO_BITACORA_CAMBIOS);
            bool prestamos = Tiene(PERMISO_PRESTAMOS);

            btnUsuarios.Visible = usuarios;
            btnPerfiles.Visible = perfiles;
            btnBackUp.Visible = respaldos;
            btnRestore.Visible = respaldos;
            btnBitacora.Visible = bitacora;
            btnDigitoVerificador.Visible = digitos;
            btnAdmin.Visible = usuarios || perfiles || respaldos || bitacora || digitos;

            btnVentas.Visible = ventas;

            btnCliente.Visible = maestros;
            btnBitacoraCambios.Visible = bitacoraCambios;
            btnMaestro.Visible = maestros || bitacoraCambios;

            btnPrestamosDesplegable.Visible = prestamos;
            btnPrestamo.Visible = prestamos;
            btnDevolucion.Visible = prestamos;
            btnHistPrestamo.Visible = prestamos;
        }

        private bool TieneAcceso(string permiso)
        {
            if (Tiene(permiso)) return true;
            MessageBox.Show(LanguageManager.Instance.GetTraduction("msjSinPermiso"),
                LanguageManager.Instance.GetTraduction("AccesoDenegado"), MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        private void btnAdmin_Click_1(object sender, EventArgs e)
        {
            mostrarSubmenu(panelAdminSubmenu);
        }

        private void btnUsuario_Click_1(object sender, EventArgs e)
        {
            mostrarSubmenu(panelUsuarioSubmenu);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BarraTitulo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                arrastrando = true;
                posX = e.X;
                posY = e.Y;
            }
        }

        private void BarraTitulo_MouseMove(object sender, MouseEventArgs e)
        {
            if (arrastrando)
            {
                this.Location = new Point(this.Location.X + (e.X - posX), this.Location.Y + (e.Y - posY));
            }
        }

        private void btnBitacora_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Ver Bitacora")) return;
            this.Hide();
            FormBitacora formBitacora = new FormBitacora();
            formBitacora.Show();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Ver Usuarios")) return;
            this.Hide();
            Usuarios usuarios = new Usuarios();
            usuarios.Show();
        }

        private void btnReLogin_Click(object sender, EventArgs e)
        {
            if (SessionManager.Instance.Logueado())
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("YaHaySesionActiva"), LanguageManager.Instance.GetTraduction("Informacion"), MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

       
        private void btnLogout_Click(object sender, EventArgs e)
        {
            string Decision = MessageBox.Show(LanguageManager.Instance.GetTraduction("menumsj1"), LanguageManager.Instance.GetTraduction("menumsj2"), MessageBoxButtons.YesNo).ToString();
            if (Decision == "Yes")
            {
                try
                {
                    IdiomaBLL idiomaBLL = new IdiomaBLL();
                    UsuarioBLL usuarioBLL = new UsuarioBLL();

                    string username = SessionManager.Instance.UsuarioActual().Username;
                    idiomaBLL.GuardarIdioma(username, LanguageManager.Instance.CodigoIdiomaActual);

                    // El cierre de sesión debe limpiar SessionManager antes
                    // de volver a mostrar la pantalla de login.
                    usuarioBLL.Desloguear();

                    this.Hide();
                    Login login = new Login();
                    login.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Cerrar sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
        }
        

        private void btnCambiarClave_Click(object sender, EventArgs e)
        {
            this.Hide();
            CambiarContraseña cambiarContraseña = new CambiarContraseña();
            cambiarContraseña.Show();
        }

        private void btnPerfiles_Click(object sender, EventArgs e)
        {
           
            if (!TieneAcceso("Ver Perfiles")) return;
            frmGestionPerfiles gestionPerfiles = new frmGestionPerfiles();
            this.Hide();
            gestionPerfiles.Show();
        }

        private void btnBackUp_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Ver Respaldos")) return;
            this.Hide();
            FormBackup formBackup = new FormBackup();
            formBackup.Show();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Ver Respaldos")) return;
            this.Hide();
            FormRestore formRestore = new FormRestore();
            formRestore.Show();
        }

        private void BarraTitulo_MouseUp(object sender, MouseEventArgs e)
        {
            arrastrando = false;
        }

        private void btnCambiarIdioma_Click(object sender, EventArgs e)
        {
            this.Hide();
            CambiarIdioma cambiarContraseña = new CambiarIdioma();
            cambiarContraseña.Show();
        }

        private void btnDigitoVerificador_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar DigitoVerificadores")) return;
            this.Hide();
            frmReparacionDV frmReparacionDV = new frmReparacionDV();
            frmReparacionDV.Show();
        }

        private void btnMaestro_Click(object sender, EventArgs e)
        {
            mostrarSubmenu(panelMaestroSubmenu);
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar Ventas")) return;
            this.Hide();
            FormVenta formVenta = new FormVenta(SessionManager.Instance.UsuarioActual().DNI);
            formVenta.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar Maestros")) return;
            this.Hide();
            formClientes formCliente = new formClientes();
            formCliente.Show();
        }

        private void btnPrestamosDesplegable_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar Prestamo")) return;
            mostrarSubmenu(panelPrestamosSubmenu);
        }

        private void btnPrestamo_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar Prestamo")) return;
            this.Hide();
            formPrestamo formPrestamo = new formPrestamo();
            formPrestamo.Show();
        }

        private void btnDevolucion_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar Prestamo")) return;
            this.Hide();
            formDevolucion formDevolucion = new formDevolucion();
            formDevolucion.Show();
        }

        private void btnHistPrestamo_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso("Gestionar Prestamo")) return;
            this.Hide();
            formHistorialPrestamos formHistorialPrestamos = new formHistorialPrestamos();
            formHistorialPrestamos.Show();
        }

        private void btnBitacoraCambios_Click(object sender, EventArgs e)
        {
            if (!TieneAcceso(PERMISO_BITACORA_CAMBIOS)) return;
            this.Hide();
            frmBitacoraDeCambios formBitacoraDeCambios = new frmBitacoraDeCambios();
            formBitacoraDeCambios.Show();
        }

        // D02: ayuda en línea del idioma activo (también se abre con F1 desde cualquier pantalla).
        private void btnAyuda_Click(object sender, EventArgs e)
        {
            try
            {
                string rutaArchivo = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Alejandría – Manual de Usuario.pdf");

                if (System.IO.File.Exists(rutaArchivo))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = rutaArchivo,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("msjArchivoNoEncontrado"), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("msjErrorAbrirArchivo") + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            btnAdmin.Text = LanguageManager.Instance.GetTraduction("btnAdmin");
            btnUsuarios.Text = LanguageManager.Instance.GetTraduction("btnUsuarios");
            btnPerfiles.Text = LanguageManager.Instance.GetTraduction("btnPerfiles");
            btnBackUp.Text = LanguageManager.Instance.GetTraduction("btnBackUp");
            btnRestore.Text = LanguageManager.Instance.GetTraduction("btnRestore");
            btnBitacora.Text = LanguageManager.Instance.GetTraduction("btnBitacora");
            btnDigitoVerificador.Text = LanguageManager.Instance.GetTraduction("btnDigitoVerificador");
            btnVentas.Text = LanguageManager.Instance.GetTraduction("btnVentas");
            btnMaestro.Text = LanguageManager.Instance.GetTraduction("btnMaestro");
            btnCliente.Text = LanguageManager.Instance.GetTraduction("btnClientes");
            btnUsuario.Text = LanguageManager.Instance.GetTraduction("btnUsuario");
            btnReLogin.Text = LanguageManager.Instance.GetTraduction("btnReLogin");
            btnCambiarClave.Text = LanguageManager.Instance.GetTraduction("btnCambiarClave");
            btnLogout.Text = LanguageManager.Instance.GetTraduction("btnLogout");
            btnCambiarIdioma.Text = LanguageManager.Instance.GetTraduction("btnCambiarIdioma");
            btnPrestamosDesplegable.Text = LanguageManager.Instance.GetTraduction("btnPrestamosDesplegable");
            btnPrestamo.Text = LanguageManager.Instance.GetTraduction("btnPrestamo");
            btnDevolucion.Text = LanguageManager.Instance.GetTraduction("btnDevolucion");
            btnHistPrestamo.Text = LanguageManager.Instance.GetTraduction("btnHistPrestamo");
        }
    }
}
