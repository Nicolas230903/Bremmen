using BE.NET8.Entidades;
using BLL.NET8.Negocio;
using DocumentFormat.OpenXml.Wordprocessing;
using Guna.UI2.WinForms;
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
using Control = System.Windows.Forms.Control;

namespace GUI.NET8
{
    public partial class FrmVendedores : Form, IconfirmarSalida
    {
        BLL_Vendedor bllVendedor = new BLL_Vendedor();
        private BindingSource bindingSource = new BindingSource();
        public FrmVendedores()
        {
            InitializeComponent();
            CargarTipo();
            CargarVendedores();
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

        void CargarVendedores()
        {
            DataTable dtv = bllVendedor.GetVendedores();
            dgvVendedores.DataSource = dtv;
            bindingSource.DataSource = dtv;

            dgvVendedores.DataSource = bindingSource;
            dgvVendedores.ClearSelection();
        }
        private void CargarTipo()
        {
            cmbTipoVendedor.Items.Clear();
            cmbTipoVendedor.Items.Add("Vendedor");
            cmbTipoVendedor.Items.Add("Revendedor");
            cmbTipoVendedor.SelectedIndex = 0;
        }

        public bool hayCambios = false;

        private void FrmVendedores_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }

            this.KeyPreview = true;

            cmbTipoVendedor.SelectedIndex = 0;
            cmbTipoVendedor_SelectedIndexChanged(null, null);

            dgvVendedores.Columns[0].Visible = false;

        }

        private List<Guna2TextBox> ObtenerTextBoxes(Control parent)
        {
            List<Guna2TextBox> lista = new();

            foreach (Control c in parent.Controls)
            {
                if (c is Guna2TextBox tb)
                    lista.Add(tb);

                if (c.HasChildren)
                    lista.AddRange(ObtenerTextBoxes(c));
            }

            return lista;
        }

        private void cmbTipoVendedor_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esRevendedor = cmbTipoVendedor.SelectedIndex == 1;
            txtCUIT.Enabled = esRevendedor;
            txtRsocial.Enabled = esRevendedor;
            txtLimCred.Enabled = esRevendedor;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtComision.Text, out decimal comision))
            {
                MessageBox.Show("Comisión inválida");
                return;
            }

            var vendedor = new Vendedor
            {
                Nombre = txtNombre.Text ?? "",
                Apellido = txtApellido.Text ?? "",
                DNI = txtDNI.Text ?? "",
                CUIT = txtCUIT.Text ?? "1111111111",
                RazonSocial = txtRsocial.Text ?? "",
                Localidad = txtLocalidad.Text ?? "",
                Zona = txtZona.Text ?? "",
                Provincia = txtProvincia.Text ?? "",
                Direccion = txtDireccion.Text ?? "",
                Telefono = txtTelefono.Text ?? "",
                Email = txtCorreo.Text ?? "",
                Tipo = cmbTipoVendedor.SelectedIndex == 0 ? "V" : "R",
                PorcentajeComision = comision,
                LimiteCredito = decimal.TryParse(txtLimCred.Text, out decimal lim) ? lim : 0,
                Codigo = txtCodigo.Text ?? "",
                Activo = true,
                SaldoInicial = Convert.ToDecimal(txtSaldoInicial.Text),

            };

            bllVendedor.Insertar(vendedor);
            CargarVendedores();
            MessageBox.Show("Vendedor guardado correctamente");
            Limpiar();
        }

        private void Limpiar()
        {
            txtClienteID.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDireccion.Clear();
            txtCUIT.Clear();
            txtDNI.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtZona.Clear();
            txtProvincia.Clear();
            txtLocalidad.Clear();
            txtRsocial.Clear();
            txtCodigo.Clear();
            txtComision.Clear();
            txtLimCred.Clear();
            cmbTipoVendedor.SelectedIndex = 0;
            dgvVendedores.ClearSelection();
        }

        private void dgvVendedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVendedores.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvVendedores.SelectedRows[0];

            txtClienteID.Text = row.Cells["Vendedor_ID"].Value.ToString();
            txtCodigo.Text = row.Cells["Codigo"].Value.ToString();
            txtNombre.Text = row.Cells["Nombre"].Value.ToString();
            txtApellido.Text = row.Cells["Apellido"].Value.ToString();
            txtDNI.Text = row.Cells["DNI"].Value.ToString();
            txtCUIT.Text = row.Cells["CUIT"].Value.ToString();
            txtRsocial.Text = row.Cells["RazonSocial"].Value.ToString();
            txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
            txtCorreo.Text = row.Cells["Email"].Value.ToString();
            txtProvincia.Text = row.Cells["Provincia"].Value.ToString();
            txtDireccion.Text = row.Cells["Direccion"].Value.ToString();
            txtLocalidad.Text = row.Cells["Localidad"].Value.ToString();
            txtZona.Text = row.Cells["Zona"].Value.ToString();
            txtComision.Text = row.Cells["PorcentajeComision"].Value.ToString();
            txtLimCred.Text = row.Cells["LimiteCredito"].Value.ToString();

            string tipo = row.Cells["Tipo"].Value.ToString();
            cmbTipoVendedor.SelectedIndex = tipo == "R" ? 1 : 0;

            chkActivo.Checked = Convert.ToBoolean(row.Cells["Activo"].Value);

            btnAgregar.Enabled = true;
            btnModificar.Enabled = true;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtClienteID.Text, out int id))
            {
                MessageBox.Show("Seleccione un vendedor");
                return;
            }

            if (!decimal.TryParse(txtComision.Text, out decimal comision))
            {
                MessageBox.Show("Comisión inválida");
                return;
            }

            // Validación específica revendedor
            if (cmbTipoVendedor.SelectedIndex == 1)
            {
                if (string.IsNullOrWhiteSpace(txtCUIT.Text))
                {
                    MessageBox.Show("El CUIT es obligatorio para revendedores");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtRsocial.Text))
                {
                    MessageBox.Show("La razón social es obligatoria");
                    return;
                }
            }

            Vendedor vendedor = new Vendedor
            {
                Vendedor_ID = id,
                Codigo = txtCodigo.Text ?? "",
                Nombre = txtNombre.Text ?? "",
                Apellido = txtApellido.Text ?? "",
                DNI = txtDNI.Text ?? "",
                CUIT = txtCUIT.Text ?? "",
                RazonSocial = txtRsocial.Text ?? "",
                Provincia = txtProvincia.Text ?? "",
                Telefono = txtTelefono.Text ?? "",
                Email = txtCorreo.Text ?? "",
                Direccion = txtDireccion.Text ?? "",
                Localidad = txtLocalidad.Text ?? "",
                Zona = txtZona.Text ?? "",
                Tipo = cmbTipoVendedor.SelectedIndex == 0 ? "V" : "R",
                PorcentajeComision = comision,
                LimiteCredito = decimal.TryParse(txtLimCred.Text, out decimal lim) ? lim : 0,
                Activo = chkActivo.Checked,
                SaldoInicial = Convert.ToDecimal(txtSaldoInicial.Text),
            };

            bllVendedor.Update(vendedor);

            MessageBox.Show("Vendedor actualizado correctamente");

            Limpiar();
            CargarVendedores();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void btnDeseleccionar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void FrmVendedores_KeyDown(object sender, KeyEventArgs e)
        {
            if (!(ActiveControl is Guna2TextBox actual))
                return;

            int filaActual = formContainer.GetRow(actual);
            int colActual = formContainer.GetColumn(actual);

            int filaDestino = filaActual;
            int colDestino = colActual;

            switch (e.KeyCode)
            {
                case Keys.Right:
                    colDestino++;
                    break;

                case Keys.Left:
                    colDestino--;
                    break;

                case Keys.Down:
                    filaDestino++;
                    break;

                case Keys.Up:
                    filaDestino--;
                    break;

                default:
                    return;
            }

            Control siguiente = ObtenerControlEnCelda(filaDestino, colDestino);

            if (siguiente is Guna2TextBox tb)
            {
                tb.Focus();
                e.SuppressKeyPress = true; // 🔥 evita mover el cursor
            }
        }

        private Control ObtenerControlEnCelda(int fila, int columna)
        {
            foreach (Control c in formContainer.Controls)
            {
                if (formContainer.GetRow(c) == fila &&
                    formContainer.GetColumn(c) == columna)
                {
                    return c;
                }
            }
            return null;
        }


        private double Distancia(Control a, Control b)
        {
            int dx = a.Left - b.Left;
            int dy = a.Top - b.Top;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private void FrmVendedores_KeyDown_1(object sender, KeyEventArgs e)
        {
            FrmVendedores_KeyDown(sender, e);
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }
    }
}
