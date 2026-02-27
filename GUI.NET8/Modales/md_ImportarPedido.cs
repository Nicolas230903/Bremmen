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

namespace GUI.NET8.Modales
{
    public partial class md_ImportarPedido : Form
    {
        public md_ImportarPedido()
        {
            InitializeComponent();
        }

        BLL_Presupuesto bllVenta = new BLL_Presupuesto();

        private void btnCrearPresupuesto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "CSV (*.csv)|*.csv"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                DataTable csv = LeerCSV(ofd.FileName);

                bllVenta.ImportarVenta(csv);

                MessageBox.Show("Ventas importadas correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private DataTable LeerCSV(string path)
        {
            DataTable dt = new DataTable();

            using (TextFieldParser parser = new TextFieldParser(path))
            {
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

                string[] headers = parser.ReadFields();
                foreach (string h in headers)
                    dt.Columns.Add(h);

                while (!parser.EndOfData)
                {
                    string[] fields = parser.ReadFields();
                    dt.Rows.Add(fields);
                }
            }

            return dt;
        }

        private void md_ImportarPedido_Load(object sender, EventArgs e)
        {

        }
    }
}
