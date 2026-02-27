using BE;
using BLL.Contabilidad;
using BLL.Negocio;
using Microsoft.VisualBasic.FileIO;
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
    public partial class Frm_Rubros : Form, IconfirmarSalida
    {
        public bool hayCambios = false;
        BLL_Rubros bllrubros = new BLL_Rubros();
        public Frm_Rubros()
        {
            InitializeComponent();
        }

        Rubros rb = new Rubros();
        DataTable dt;

        void GetRubros()
        {
            dt = bllrubros.GetRubros();
            dgvRubros.DataSource = null;
            dgvRubros.DataSource = dt;
        }

        private void Frm_Rubros_Load_1(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }
            GetRubros();

            dgvRubros.Columns[0].Visible = false;

        }

        private void dgvRubros_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvRubros.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvRubros.SelectedRows[0];

                txtID.Text = row.Cells["Rubro_ID"].Value.ToString();
                txtNomnre.Text = row.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descripcion"].Value.ToString();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                rb.Nombre = txtNomnre.Text;
                rb.Descripcion = txtDescripcion.Text;

                int result = bllrubros.InsertRubros(rb);

                if (result != 0)
                {
                    MessageBox.Show("Rubro agregado correctamtne");

                }
                else
                {
                    MessageBox.Show("Error al agregar el rubro");

                }

                GetRubros();

                txtNomnre.Clear();
                txtDescripcion.Clear();
                txtID.Clear();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                rb.Rubro_ID = Convert.ToInt32(txtID.Text);
                rb.Nombre = txtNomnre.Text;
                rb.Descripcion = txtDescripcion.Text;

                int result = bllrubros.UpdateRubro(rb);

                if (result != 0)
                {
                    MessageBox.Show("Rubro modificado con exito");

                }
                else
                {
                    MessageBox.Show("Error al modificar el rubro");
                }

                GetRubros();
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Seleccione un rubro para eliminar.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "¿Está seguro que desea eliminar este rubro?\n\nEsta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return; // ❌ cancelado por el usuario

            try
            {
                int result = bllrubros.DeleteRubro(Convert.ToInt32(txtID.Text));

                if (result != 0)
                {
                    MessageBox.Show("Rubro eliminado correctamente",
                                    "Éxito",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el rubro porque está siendo utilizado.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                }

                GetRubros();
                txtNomnre.Clear();
                txtDescripcion.Clear();
                txtID.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el rubro.\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            dgvRubros.ClearSelection();
            txtNomnre.Clear();
            txtDescripcion.Clear();
            txtID.Clear();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "CSV (*.csv)|*.csv"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            DataTable csv = LeerCSV(ofd.FileName);


            bllrubros.ImportarRubrosDesdeCSV(csv);

            MessageBox.Show("Rubros importados correctamente");
        }

        private DataTable LeerCSV(string path)
        {
            DataTable dt = new DataTable();

            using (TextFieldParser parser = new TextFieldParser(path))
            {
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

                // Leer headers
                string[] headers = parser.ReadFields();
                foreach (string h in headers)
                    dt.Columns.Add(h);

                // Leer filas
                while (!parser.EndOfData)
                {
                    string[] fields = parser.ReadFields();
                    dt.Rows.Add(fields);
                }
            }

            return dt;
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

        private void Frm_Rubros_TextChanged(object sender, EventArgs e)
        {
            hayCambios = true;
        }
    }
}
