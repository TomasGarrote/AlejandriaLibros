using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using Servicios;

namespace GUI
{
    public partial class Login : Form,IObserver
    {
        BitacoraBLL bitacoraBLL = new BitacoraBLL();
        int posX, posY;
        bool arrastrando = false;
        public Login()
        {
            InitializeComponent();
            IniciarControles();
        }

        private void IniciarControles()
        {
            txtContraseña.UseSystemPasswordChar = false;
            MostrarClave(false);
        }

        private void MostrarClave(bool mostrar)
        {
            if (mostrar)
            {
                pbMostrarClave.Image = Properties.Resources.OjoAbierto;
            }else
            {
                pbMostrarClave.Image = Properties.Resources.OjoCerrado;
            }
        }


        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            arrastrando = false;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (arrastrando)
            {
                this.Location = new Point(this.Location.X + (e.X - posX), this.Location.Y + (e.Y - posY));
            }
        }

        private void pbMostrarClave_Click(object sender, EventArgs e)
        {
            bool mostrar = txtContraseña.UseSystemPasswordChar;
            if (mostrar)
            {
                MostrarClave(false);
                txtContraseña.UseSystemPasswordChar = false;
            }
            else
            {
                MostrarClave(true);
                txtContraseña.UseSystemPasswordChar = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCamposVacios()) return;

                UsuarioBLL usuarioBLL = new UsuarioBLL();

                if (usuarioBLL.ValidarNuevoUsuario(txtUsuario.Text, txtContraseña.Text))
                {
                    MessageBox.Show("Debe crear una nueva contraseña.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    CambiarContraseña cambioContraseña = new CambiarContraseña();
                    cambioContraseña.ShowDialog();
                    return;
                }

                switch (usuarioBLL.Login(txtUsuario.Text, txtContraseña.Text))
                {
                    case LoginResultado.ContraseñaIncorrecta:
                        MostrarAviso("Contraseña incorrecta. Vuelva a intentar.\nRecuerde que al tercer intento fallido el usuario se bloquea.", "Contraseña incorrecta");
                        LimpiarContraseña();
                        return;

                    case LoginResultado.UsuarioNoEncontrado:
                        MostrarAviso("El usuario ingresado no existe. Verifique el nombre de usuario e intente nuevamente.", "Usuario incorrecto");
                        txtContraseña.Clear();
                        txtUsuario.Focus();
                        txtUsuario.SelectAll();
                        return;

                    case LoginResultado.Bloqueado:
                        MessageBox.Show("El usuario está bloqueado. Contacte al administrador para desbloquearlo.", "Usuario bloqueado", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        LimpiarContraseña();
                        return;

                    case LoginResultado.Valido:
                        IniciarSesion(usuarioBLL);
                        return;

                    default:
                        MostrarError("No se pudo iniciar sesión. Vuelva a intentar.");
                        return;
                }
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo iniciar sesión.\n\nDetalle: " + ex.Message);
            }
        }

        private void IniciarSesion(UsuarioBLL usuarioBLL)
        {
            IdiomaBLL idiomaBLL = new IdiomaBLL();
            DigitoVerificadorBLL digitoVerificadorBLL = new DigitoVerificadorBLL();

            string username = SessionManager.Instance.UsuarioActual().Username;
            string idioma = idiomaBLL.ObtenerIdioma(username);
            var auditoria = digitoVerificadorBLL.EjecutarAuditoriaDetalladaCompleta();

            LanguageManager.Instance.CargarIdioma(idioma);

            string rol = usuarioBLL.RetornarRol(username);

            if (auditoria.Count > 0)
            {
                if (rol == "Administrador")
                {
                    this.Hide();
                    frmReparacionDV frmRep = new frmReparacionDV();
                    frmRep.Show();
                    return;
                }

                MessageBox.Show("Se detectaron inconsistencias en la base de datos. Por favor, contacte al administrador.",
                    "Error de integridad", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            Bitacora bitacora = new Bitacora();
            bitacora.Login = username;
            bitacora.Modulo = "Usuarios";
            bitacora.Evento = "Login exitoso";
            bitacora.Criticidad = 1;
            bitacoraBLL.RegistrarEvento(bitacora);

            this.Hide();
            Menu menu = new Menu();
            menu.ShowDialog();
        }

        private bool ValidarCamposVacios()
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MostrarAviso("Ingrese un usuario.", "Datos incompletos");
                txtUsuario.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(txtContraseña.Text))
            {
                MostrarAviso("Ingrese una contraseña.", "Datos incompletos");
                txtContraseña.Focus();
                return false;
            }
            return true;
        }

        private void MostrarAviso(string mensaje, string titulo)
        {
            MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LimpiarContraseña()
        {
            txtContraseña.Clear();
            txtContraseña.Focus();
        }

        private void linkCambioContraseña_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            CambiarContraseña cambioContraseña = new CambiarContraseña();
            cambioContraseña.ShowDialog();
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
        }

        private void txtContraseña_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
        }
        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                arrastrando = true;
                posX = e.X;
                posY = e.Y;
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
        }


        public void Actualizar(LanguageManager lenguaje)
        {
            throw new NotImplementedException();
        }
    }
}
