using BE.Afip;
using BLL.AFIP;
using Markbal.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Markbal.Modales
{
    public partial class Frm_ReimprimirBarras : Form
    {

        public Frm_ReimprimirBarras()
        {
            InitializeComponent();
        }

        private void Frm_ReimprimirBarras_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            txtBarras.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true; // indica que la tecla fue manejada
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void txtBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string operacionId = txtBarras.Text.Trim();

                FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                FacturaTicket factura = TicketBLL.ObtenerFactura(Convert.ToInt32(operacionId));

                if (factura != null)
                {
                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                    printer.Imprimir(); // imprime con QR
                }
                else
                {
                    MessageBox.Show("La factura todavía no fue enviada a AFIP o no existe.");
                }

                txtBarras.Clear();
            }
        }
    }
}
