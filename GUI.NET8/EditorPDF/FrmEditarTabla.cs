using BE.NET8.PlantillasPDF;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI.NET8.EditorPDF
{
    public partial class FrmEditarTabla : Form
    {
        private TableBlock table;

        public FrmEditarTabla(TableBlock block)
        {
            InitializeComponent();
            table = block;

            Inicializar();
        }

        private void Inicializar()
        {
            // Opciones para alineación
            colAlign.Items.Clear();
            colAlign.Items.AddRange(new[] { "Left", "Center", "Right" });

            // Cargar columnas ya existentes
            foreach (var col in table.Columns.OrderBy(c => c.Order))
            {
                dgv.Rows.Add(
                    col.Key,
                    col.Title,
                    col.Visible,
                    col.Order,
                    col.Width,
                    col.Align
                );
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            dgv.Rows.Add("", "", true, dgv.Rows.Count + 1, 100, "Left");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow != null)
                dgv.Rows.Remove(dgv.CurrentRow);
        }

        private bool ExisteCampo(string key)
        {
            return dgv.Rows.Cast<DataGridViewRow>()
                .Any(r => !r.IsNewRow && r.Cells[0].Value?.ToString() == key);
        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            table.Columns.Clear();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                table.Columns.Add(new TableColumn
                {
                    Key = row.Cells[colKey.Index].Value?.ToString(),
                    Title = row.Cells[colTitle.Index].Value?.ToString(),
                    Visible = Convert.ToBoolean(row.Cells[colVisible.Index].Value),
                    Order = Convert.ToInt32(row.Cells[colOrder.Index].Value),
                    Width = Convert.ToSingle(row.Cells[colWidth.Index].Value),
                    Align = row.Cells[colAlign.Index].Value?.ToString()
                });
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnAgregarEstandar_Click(object sender, EventArgs e)
        {
            var fields = TableFieldCatalog.GetStandardFields();

            foreach (var f in fields)
            {
                dgv.Rows.Add(f.Key, f.Title, true, dgv.Rows.Count + 1, f.Width, "Left");
            }
        }
    }
}
