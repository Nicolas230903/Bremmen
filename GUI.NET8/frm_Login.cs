using BE;
using BLL.Contabilidad;
using BLL.Negocio;
using Service;
using System;
using System.Data;
using System.Windows.Forms;

namespace Markbal
{
    public partial class frm_Login : Form
    {
        BLL_Usuarios pers = new BLL_Usuarios();
        BLL_Caja cajabll =new BLL_Caja();
        public frm_Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Usuarios us = new Usuarios();

            try
            {
                if (string.IsNullOrEmpty(txtUserName.Text) && string.IsNullOrEmpty(txtPassword.Text))
                {
                    MessageBox.Show("Porfavor complete todos los campos", "mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //if (!txtUserName.Text.Trim().Equals("caja1", StringComparison.OrdinalIgnoreCase))
                //{
                //    MessageBox.Show("Usuario no autorizado en esta PC.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //    return;
                //}

                us.UserName = txtUserName.Text;
                us.Password = txtPassword.Text;

                DataTable result = pers.InicioSession(us);

                if (result.Rows.Count > 0)
                {

                    Usuarios usuarioSesion = new Usuarios();
                    SessionManager.Conect(txtUserName.Text);
                    usuarioSesion.UserName = txtUserName.Text;

                    usuarioSesion = SessionManager.getPerfil();

                    int usuarioId = SessionManager._usu.UserID;

                    int cajaAbiertaId = cajabll.GET_CAJA_ABIERTA(usuarioId);

                    if (cajaAbiertaId > 0)
                    {
                        SessionManager.CajaAcutalID = cajaAbiertaId;
                    }
                    else
                    {
                        SessionManager.CajaAcutalID = 0; // no hay caja abierta
                    }

                    //MessageBox.Show($"¡Bienvenido {us.UserName}!", "Inicio de Sesión Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    frm_dashboard frmdash = new frm_dashboard(usuarioSesion);
                    this.Hide();
                    frmdash.Show();
                }
                else
                {
                    MessageBox.Show("Nombre de usuario o contraseña incorrectos", "Error de autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception er)
            {
                throw new Exception(er.Message);
            }

        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 🔹 Navegación con flechas del teclado
            if (keyData == Keys.Right)
            {
                // Ir al siguiente control (como Tab)
                SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }
            else if (keyData == Keys.Left)
            {
                // Ir al control anterior (como Shift+Tab)
                SelectNextControl(ActiveControl, false, true, true, true);
                return true;
            }else if(keyData == Keys.Enter) {
                btnLogin.PerformClick()
                    ; return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }


        //private void btnRegistrate_Click_1(object sender, EventArgs e)
        //{
        //    frm_Registrar frmRegist = new frm_Registrar();

        //    this.Hide();
        //    frmRegist.Show();
        //}

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frm_Login_Load(object sender, EventArgs e)
        {

            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += frm_Login_Shown;
        }

        private void frm_Login_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // ningún control con foco
            txtUserName.Focus();
        }
    }
}
