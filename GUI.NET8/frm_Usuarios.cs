using BE;
using BLL.Negocio;
using System;
using System.Data;
using System.Windows.Forms;

namespace Markbal
{
    public partial class frm_Usuarios : Form
    {
        BLL_Usuarios usu = new BLL_Usuarios();
        Usuarios usuario = new Usuarios();


        public void Roles()
        {
            if (usuario.IdRol == 1)
            {
                btnAgregar.Enabled = false;
                btnModificar.Enabled = false;
            }
            else
            {
                btnModificar.Enabled = true;
                btnAgregar.Enabled = true;
            }
        }


        public frm_Usuarios()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Usuarios us = new Usuarios();

            try
            {
                // Validar que todos los campos estén completos
                if (string.IsNullOrEmpty(txtUsuario.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de usuario.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtContraseña.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de contraseña.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de nombre.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtCorreo.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de correo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar que el correo contenga "@" y "."
                if (!txtCorreo.Text.Contains("@") || !txtCorreo.Text.Contains(".com"))
                {
                    MessageBox.Show("Por favor, ingrese un correo válido que contenga '@' y '.com'.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtDni.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de DNI.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar que el DNI tenga máximo 8 caracteres y sea numérico
                if (txtDni.Text.Length > 8 || !long.TryParse(txtDni.Text, out _))
                {
                    MessageBox.Show("El DNI debe tener un máximo de 8 caracteres numéricos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbRol.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor, seleccione un rol.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar que el usuario no exista
                bool Existe = usu.ExisteUsuario(txtUsuario.Text);
                if (Existe)
                {
                    MessageBox.Show("Este nombre de usuario ya existe. Por favor, elija otro.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                // Asignar valores al objeto Usuario
                us.UserName = txtUsuario.Text;
                us.Password = txtContraseña.Text;
                us.Nombre = txtNombre.Text;
                us.Correo = txtCorreo.Text;
                us.DNI = txtDni.Text;
                us.IdRol = cmbRol.SelectedIndex;
                us.Estado = true;
                us.NroCaja = Convert.ToInt32(txtNroCaja.Text);

                // Insertar usuario en la base de datos
                int Resultado = usu.InsertUsuarios(us);

                if (Resultado > 0)
                {
                    MessageBox.Show($"Usuario {us.UserName} registrado correctamente", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarGrillas();
                    GetUsuarios();
                }
                else
                {
                    MessageBox.Show("Ocurrió un error al registrar el usuario.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    GetUsuarios();
                }

            }
            catch (Exception er)
            {
                MessageBox.Show($"Ocurrió un error: {er.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        DataTable dta;

        void GetRoles()
        {
            dta = usu.GetRoles();
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = dta;
            cmbRol.DataSource = dt;
        }


        DataTable dt;
        public void GetUsuarios()
        {
            dt = usu.GetUsuarios();

            // Agregar una nueva columna para mostrar los roles como texto
            if (!dt.Columns.Contains("Rol"))
            {
                dt.Columns.Add("Rol", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    row["Rol"] = Convert.ToInt32(row["IdRol"]) == 0 ? "Admin" : "Ventas";
                }
            }

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = dt;

            // Ocultar las columnas que no se desean mostrar
            dgvUsuarios.Columns["Password"].Visible = false;
            dgvUsuarios.Columns["UserId"].Visible = false;
            dgvUsuarios.Columns["IdRol"].Visible = false; // Ocultar el IdRol original

            dgvUsuarios.Columns["Rol"].HeaderText = "Rol"; // Cambiar el encabezado si es necesario
        }


        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            Usuarios us = new Usuarios();

            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("No hay ningún usuario seleccionado para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Validar que todos los campos estén completos
                if (string.IsNullOrEmpty(txtUsuario.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de usuario.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtContraseña.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de contraseña.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtNombre.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de nombre.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtCorreo.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de correo.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar que el correo contenga "@" y "."
                if (!txtCorreo.Text.Contains("@") || !txtCorreo.Text.Contains("."))
                {
                    MessageBox.Show("Por favor, ingrese un correo válido que contenga '@' y '.'.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(txtDni.Text))
                {
                    MessageBox.Show("Por favor, complete el campo de DNI.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar que el DNI tenga máximo 8 caracteres y sea numérico
                if (txtDni.Text.Length > 8 || !long.TryParse(txtDni.Text, out _))
                {
                    MessageBox.Show("El DNI debe tener un máximo de 8 caracteres numéricos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cmbRol.SelectedIndex == -1)
                {
                    MessageBox.Show("Por favor, seleccione un rol.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Asignar valores al objeto Usuario
                us.UserID = Convert.ToInt32(txtId.Text);
                us.UserName = txtUsuario.Text;
                us.Password = txtContraseña.Text;
                us.Nombre = txtNombre.Text;
                us.Correo = txtCorreo.Text;
                us.DNI = txtDni.Text;
                us.IdRol = cmbRol.SelectedIndex;
                us.NroCaja = Convert.ToInt32(txtNroCaja.Text);
                // Determinar el estado
                us.Estado = cmbEstado.SelectedIndex == 0;

                // Modificar usuario en la base de datos
                usu.ModificarUsuarios(us);

                // Actualizar lista de usuarios
                GetUsuarios();

                MessageBox.Show("Usuario modificado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Limpiar campos
            LimpiarGrillas();
        }


        private void LimpiarGrillas()
        {
            txtId.Text = "";
            txtUsuario.Text = "";
            txtContraseña.Text = "";
            txtDni.Text = "";
            txtNombre.Text = "";
            txtCorreo.Text = "";
            cmbEstado.Text = "";
            cmbRol.Text = "";
        }

        private void btnDeseleccionar_Click(object sender, EventArgs e)
        {
            LimpiarGrillas();
            dgvUsuarios.ClearSelection();
            btnAgregar.Enabled = true;
        }

        private void frm_Usuarios_Load_1(object sender, EventArgs e)
        {

            GetUsuarios();
            cmbEstado.Items.Add(new Utilidades.OpcionCombo() { Valor = 1, Texto = "Activo" });
            cmbEstado.Items.Add(new Utilidades.OpcionCombo() { Valor = 0, Texto = "No Activo" });
            cmbRol.Items.Add(new Utilidades.OpcionCombo() { Valor = 0, Texto = "Admin" });
            cmbRol.Items.Add(new Utilidades.OpcionCombo() { Valor = 1, Texto = "Ventas" });
            cmbRol.Items.Add(new Utilidades.OpcionCombo() { Valor = 2, Texto = "Productos" });

            cmbEstado.DisplayMember = "Texto";
            cmbEstado.ValueMember = "Value";
            cmbRol.DisplayMember = "Texto";
            cmbRol.ValueMember = "Value";
            Roles();
        }


        private void dgvUsuarios_SelectionChanged_2(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dgvUsuarios.SelectedRows[0];

                string UserID = SelectedRow.Cells["UserID"].Value.ToString();
                string UserName = SelectedRow.Cells["UserName"].Value.ToString();
                string Nombre = SelectedRow.Cells["Nombre"].Value.ToString();
                string Password = SelectedRow.Cells["Password"].Value.ToString();
                string Correo = SelectedRow.Cells["Correo"].Value.ToString();
                string Dni = SelectedRow.Cells["Dni"].Value.ToString();
                bool Estado = Convert.ToBoolean(SelectedRow.Cells["Estado"].Value);
                string Rol = SelectedRow.Cells["IdRol"].Value.ToString();

                txtId.Text = UserID;
                txtDni.Text = Dni;
                txtNombre.Text = Nombre;
                txtCorreo.Text = Correo;
                txtUsuario.Text = UserName;
                txtContraseña.Text = Password;
                cmbEstado.Text = Estado ? "Activo" : "No Activo";

                //if(Convert.ToInt32(Estado) == true)
                //{

                //}

                if (Convert.ToInt32(Rol) == 0)
                {
                    cmbRol.Text = "Admin";
                }
                else
                {
                    cmbRol.Text = "Ventas";
                }




                btnAgregar.Enabled = false;

                btnModificar.Enabled = true;

            }
        }
    }

}
