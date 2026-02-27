using BE.Afip;
using BE.Compras;
using BLL.AFIP;
using BLL.Compras;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VACC;

namespace Markbal
{
    public partial class Frm_Proveedores : Form,IconfirmarSalida
    {
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        Proveedores pr = new Proveedores();
        private BindingSource bindingSource = new BindingSource();
        public Frm_Proveedores()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text) || string.IsNullOrEmpty(txtCUIT.Text) || string.IsNullOrEmpty(txtCodigo.Text))
            {
                MessageBox.Show("porfavor complete los campos nombre y cuit");
                return;
            }
            try
            {
                pr = new Proveedores
                {
                    Nombre = txtNombre.Text,
                    CUIT = txtCUIT.Text,
                    Direccion = txtDireccion.Text,
                    Telefono = txtTelefono.Text,
                    Email = txtCorreo.Text,
                    Estado = true,
                    Codigo = "PR-" + txtCodigo.Text,
                    Notas = txtNotas.Text,
                    RazonSocial = txtRazonSocial.Text
                };

                int id = bllproveedor.InsertProveedores(pr);
                if (id != -1)
                {
                    MessageBox.Show($"Proveedor agregado con ID: {id}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    GetProveedores(); // refresca grilla
                }
                else
                {
                    MessageBox.Show($"Error al agregar el proveedor", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;// refresca grilla
                }


            }
            catch (Exception)
            {

                throw;
            }

        }

        DataTable dt;
        public bool hayCambios = false;
        void GetProveedores()
        {
            dt = bllproveedor.GetProveedores();

            bindingSource.DataSource = dt;
            dtgvProveedores.DataSource = bindingSource;

            dtgvProveedores.ClearSelection();
        }
        private void Frm_Proveedores_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }

            GetProveedores();
            txtBusqueda.Focus();

            dtgvProveedores.Columns[0].Visible = false;

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

            try
            {
                if (dtgvProveedores.SelectedRows.Count > 0)
                {
                    pr = new Proveedores
                    {
                        Proveedor_ID = Convert.ToInt32(dtgvProveedores.SelectedRows[0].Cells["Proveedor_ID"].Value),
                        Nombre = txtNombre.Text,
                        CUIT = txtCUIT.Text,
                        Direccion = txtDireccion.Text,
                        Telefono = txtTelefono.Text,
                        Email = txtCorreo.Text,
                        Codigo = txtCodigo.Text,
                        Estado = chkActivo.Checked,
                        Notas = txtNotas.Text,
                        RazonSocial = txtRazonSocial.Text,
                    };


                    bllproveedor.UpdateProveedores(pr);

                    MessageBox.Show("Proveedor actualizado correctamente");
                    GetProveedores();
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un proveedor primero");
                    return;
                }
            }
            catch (Exception)
            {

                throw;
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dtgvProveedores.SelectedRows.Count > 0)
            {
                int proveedorId = Convert.ToInt32(dtgvProveedores.SelectedRows[0].Cells["Proveedor_ID"].Value);

                DialogResult dr = MessageBox.Show("¿Está seguro de eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {

                    bllproveedor.DeleteProveedores(proveedorId);

                    MessageBox.Show("Proveedor eliminado correctamente");
                    GetProveedores();
                }
            }
            else
            {
                MessageBox.Show("Debe seleccionar un proveedor primero");
                return;
            }
        }



        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtBusqueda.Text.Trim();

            if (bindingSource.DataSource is DataTable dt)
            {
                if (string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    bindingSource.RemoveFilter();
                    return;
                }

                List<string> condiciones = new List<string>();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        condiciones.Add($"{col.ColumnName} LIKE '%{textoBusqueda}%'");
                    }
                    else if (col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.DataType == typeof(double))
                    {
                        if (decimal.TryParse(textoBusqueda, out decimal numericValue))
                        {
                            condiciones.Add($"{col.ColumnName} = {numericValue}");
                        }
                    }
                }

                if (condiciones.Count > 0)
                {
                    bindingSource.Filter = string.Join(" OR ", condiciones);
                }
                else
                {
                    bindingSource.RemoveFilter();
                }
            }
        }

        private void txtCUIT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {

                e.Handled = true;
            }
        }

        private void txtNroComp_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void txtCUIT_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void bntBuscarCuit_Click(object sender, EventArgs e)
        {
            try
            {
                var cfg = new BLL_AfipConfig().GetDatos();

                AfipConfig.ServiceId = "ws_sr_constancia_inscripcion";

                var afip = new AfipService();
                var ticket = afip.Autenticar("ws_sr_constancia_inscripcion");

                var padron = new AfipWsPadronService();
                var persona = padron.BuscarPersona(ticket, cfg.Cuit.ToString(), long.Parse(txtCUIT.Text));


                if (persona != null)
                {
                    txtNombre.Text = persona.Nombre;

                    txtCodigo.Text = persona.Nomenclador + persona.NumeroDocumento;
                    txtDireccion.Text = persona.Direccion;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error consultando AFIP: " + ex.Message);
            }
        }

        private void dtgvProveedores_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dtgvProveedores.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dtgvProveedores.SelectedRows[0];

                txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
                txtCUIT.Text = row.Cells["CUIT"].Value?.ToString();
                txtDireccion.Text = row.Cells["Direccion"].Value?.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
                txtCorreo.Text = row.Cells["Email"].Value?.ToString();
                txtCodigo.Text = row.Cells["Codigo"].Value.ToString();
                txtNotas.Text = row.Cells["Notas"].Value.ToString();
                txtRazonSocial.Text = row.Cells["RazonSocial"].Value.ToString();

                // Estado (si lo tenés en la grilla)
                if (row.Cells["Estado"].Value != DBNull.Value)
                {
                    chkActivo.Checked = Convert.ToBoolean(row.Cells["Estado"].Value);
                }
                else
                {
                    chkActivo.Checked = false;
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            dtgvProveedores.ClearSelection();
            txtCodigo.Clear();
            txtNombre.Clear();
            txtCUIT.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtClienteID.Clear();
            txtDireccion.Clear();
        }

        public bool PuedeCerrar()
        {
            if (!hayCambios)
                return true;

            var result = MessageBox.Show(
                "Hay cambios sin guardar. ¿Seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            return result == DialogResult.Yes;
        }
    }
}
