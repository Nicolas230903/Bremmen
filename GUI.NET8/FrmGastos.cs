using BE;
using BE.NET8.Contabilidad;
using BLL.NET8.Contabilidad;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VACC
{
    public partial class FrmGastos : Form
    {
        BLL_CuentaCorrienteGastos bllgastos = new BLL_CuentaCorrienteGastos();
        public FrmGastos()
        {
            InitializeComponent();
            GetGastos();
        }

        void GetGastos()
        {
            DataTable dt = bllgastos.GetGastos();
            bindingSource.DataSource = dt;

            dgvGastos.DataSource = bindingSource;

        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGasto_ID.Text))
            {
                MessageBox.Show("Seleccione un gasto para eliminar.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "¿Está seguro que desea eliminar este gasto?\n\nEl gasto será eliminado por completo.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return; // ❌ cancelado

            try
            {
                Clientes cl = new Clientes
                {
                    Activo = false // baja lógica
                };

                bllgastos.DeleteGastos(Convert.ToInt32(txtGasto_ID.Text));

                GetGastos();

                MessageBox.Show("Gasto eliminado correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el Gasto.\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre porfavor");
                return;
            }

            try
            {
                Gastos gs = new Gastos
                {
                    Nombre = txtNombre.Text,
                    Observaciones = txtObservaciones.Text
                };


                bllgastos.InsertGastos(gs);

                GetGastos();

                MessageBox.Show("Gasto creado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtNombre.Clear();
            txtObservaciones.Clear();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre porfavor");
                return;
            }

            try
            {
                Gastos gs = new Gastos
                {
                    Gasto_ID = Convert.ToInt32(txtGasto_ID.Text),
                    Nombre = txtNombre.Text,
                    Observaciones = txtObservaciones.Text
                };


                bllgastos.UpdateGastos(gs);

                GetGastos();

                MessageBox.Show("Gasto modificado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtNombre.Clear();
            txtObservaciones.Clear();
        }

        private void dgvGastos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGastos.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvGastos.SelectedRows[0];

                txtGasto_ID.Text = row.Cells["Gasto_ID"].Value.ToString();
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtObservaciones.Text = row.Cells["Observaciones"].Value.ToString();
            }
        }

        BindingSource bindingSource = new BindingSource();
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

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void btnDeseleccionar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtObservaciones.Clear();
            txtGasto_ID.Clear();
        }

        private void buttonsPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
