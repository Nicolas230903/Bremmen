using BLL.Contabilidad;
using DocumentFormat.OpenXml.Drawing;
using Guna.UI2.WinForms;
using Markbal.Modales;
using Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Markbal
{
    public partial class frmCaja : Form
    {
        BLL_Caja bllCaja = new BLL_Caja();
        int cajaActualId = 0;

        public frmCaja()
        {
            InitializeComponent();
        }

        private void btnAbrirCaja_Click(object sender, EventArgs e)
        {
            if(SessionManager.CajaAcutalID > 0)
            {
                MessageBox.Show("YA existe una caja abierta");
                return;
            }
            if(txtSaldoInicial.Text == "")
            {
                MessageBox.Show("porfavor ingrese un monto");
                return;
            }

            decimal saldoInicial = decimal.Parse(txtSaldoInicial.Text);
            int usuarioId = SessionManager._usu.UserID;
            int nroCaja = SessionManager._usu.NroCaja;
            cajaActualId = bllCaja.AbrirCaja(saldoInicial, usuarioId, nroCaja);
            SessionManager.CajaAcutalID = cajaActualId;
            MessageBox.Show("✅ Caja abierta correctamente");
            this.Close();
        }

        private void btnRegistrarMovimiento_Click(object sender, EventArgs e)
        {
            
            // 🔹 Preguntar si el ajuste es ingreso o egreso
            DialogResult result = MessageBox.Show(
                "¿El ajuste es un INGRESO (Ponga SI) o un EGRESO (Ponga NO)?",
                "Tipo de Ajuste",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button1);

            // Yes → INGRESO, No → EGRESO, Cancel → no hace nada
            string tipoMovimiento = "";
            if (result == DialogResult.Yes)
                tipoMovimiento = "INGRESO";
            else if (result == DialogResult.No)
                tipoMovimiento = "EGRESO";
            else
                return;

            decimal monto = Convert.ToDecimal(txtMontoAjuste.Text);

             bllCaja.RegistrarMovimiento(
                SessionManager.CajaAcutalID,
                tipoMovimiento,     // "INGRESO" o "EGRESO"
                "Efectivo",         // Forma de pago
                monto,
                "AJUSTE DE CAJA",   // Observación
                0);                 // Presupuesto_ID opcional

       
            dgvMovimientos.DataSource = bllCaja.GetMovimientos(SessionManager.CajaAcutalID);
            ActualizarSaldos();
            MessageBox.Show("✅ Ajuste registrado correctamente.");
            guna2CheckBox1.Checked = false;
            txtMontoAjuste.Visible = false;
            label1.Visible = false;
            txtMontoAjuste.Text = "";
            btnRegistrarMovimiento.Visible = false;
        }

        private void btnCerrarCaja_Click(object sender, EventArgs e)
        {
            try
            {
                if (SessionManager.CajaAcutalID > 0)
                {
                    using (frmArqueoCaja arqueo = new frmArqueoCaja())
                    {
                        if (arqueo.ShowDialog() == DialogResult.OK)
                        {
                            decimal efectivoContado = arqueo.efectivoContado;

                            bllCaja.CerrarCaja(SessionManager.CajaAcutalID, efectivoContado);

                            DataTable dt = bllCaja.GET_Totales(SessionManager.CajaAcutalID);
                            if (dt.Rows.Count > 0)
                            {
                                DataRow row = dt.Rows[0];
                                // 3️⃣ Imprimo ticket de cierre en POS80
                                ImprimirCierreCaja(row, efectivoContado);
                            }

                            MessageBox.Show($"✅ Caja cerrada.\nEfectivo contado: {efectivoContado:C}",
                                "Cierre de Caja", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            SessionManager.CajaAcutalID = 0;
                            this.Close();
                            
                        }
                    }
                }
                else
                {
                    MessageBox.Show("⚠️ No hay ninguna caja abierta en esta sesión.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void frmCaja_Load(object sender, EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnAbrirCaja.PerformClick();
                return true;
            }

            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            if (keyData == Keys.Return)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frmCaja_Load_1(object sender, EventArgs e)
        {
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frmCaja_Shown;

            if (SessionManager.CajaAcutalID > 0)
            {
                dgvMovimientos.DataSource = bllCaja.GetMovimientos(SessionManager.CajaAcutalID);
                ActualizarSaldos();
            }

            if(SessionManager._usu.UserID == 1 || SessionManager._usu.UserID == 2)
            {
                lblRentabilidad.Visible = true;
            }
        }


        void ActualizarSaldos()
        {
            DataTable dt = bllCaja.GET_Totales(SessionManager.CajaAcutalID);

            if(dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                lblTotalEfectivo.Text = $"Efectivo: {Convert.ToDecimal(row["TotalEfectivo"]):N2}";
                lblTotalTransferencia.Text = $"Transferencia: {Convert.ToDecimal(row["TotalTransferencia"]):N2}";
                lblTotalQR.Text = $"QR: {Convert.ToDecimal(row["TotalQR"]):N2}";
                lblTotalDebito.Text = $"Débito: {Convert.ToDecimal(row["TotalDebito"]):N2}";
                lblTotalCredito.Text = $"Crédito: {Convert.ToDecimal(row["TotalCredito"]):N2}";
                lblRentabilidad.Text = $"Rentabilidad: {Convert.ToDecimal(row["Rentabilidad"]):N2}";
            }
        }

        private void ImprimirCierreCaja(DataRow row, decimal efectivoContado)
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrinterSettings.PrinterName = "POS80 Printer";

            // Ticket de 80mm
            PaperSize ticket = new PaperSize("Ticket", 320, 1000);
            printDoc.DefaultPageSettings.PaperSize = ticket;

            printDoc.PrintPage += (sender, e) =>
            {
                Font fuenteTitulo = new Font("Consolas", 12, FontStyle.Bold);
                Font fuenteNormal = new Font("Consolas", 9);
                float y = 10;
                int ancho = ticket.Width;

                // ---------- CABECERA ----------
                string titulo = "*** CIERRE DE CAJA ***";
                e.Graphics.DrawString(titulo, fuenteTitulo, Brushes.Black,
                    (ancho - e.Graphics.MeasureString(titulo, fuenteTitulo).Width) / 2, y);
                y += 30;

                e.Graphics.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fuenteNormal, Brushes.Black, 10, y);
                y += 25;

                // ---------- TOTALES ----------
                e.Graphics.DrawString($"Efectivo (Sistema): {Convert.ToDecimal(row["TotalEfectivo"]):N2}", fuenteNormal, Brushes.Black, 10, y); y += 20;
                e.Graphics.DrawString($"Efectivo Contado: {efectivoContado:N2}", fuenteNormal, Brushes.Black, 10, y); y += 20;
                e.Graphics.DrawString($"Transferencia: {Convert.ToDecimal(row["TotalTransferencia"]):N2}", fuenteNormal, Brushes.Black, 10, y); y += 20;
                e.Graphics.DrawString($"QR: {Convert.ToDecimal(row["TotalQR"]):N2}", fuenteNormal, Brushes.Black, 10, y); y += 20;
                e.Graphics.DrawString($"Débito: {Convert.ToDecimal(row["TotalDebito"]):N2}", fuenteNormal, Brushes.Black, 10, y); y += 20;
                e.Graphics.DrawString($"Crédito: {Convert.ToDecimal(row["TotalCredito"]):N2}", fuenteNormal, Brushes.Black, 10, y); y += 20;
                //e.Graphics.DrawString($"Rentabilidad: {Convert.ToDecimal(row["Rentabilidad"]):N2}", fuenteNormal, Brushes.Black, 10, y); y += 30;

                // ---------- PIE ----------
                string gracias = "Caja cerrada correctamente";
                e.Graphics.DrawString(gracias, fuenteNormal, Brushes.Black,
                    (ancho - e.Graphics.MeasureString(gracias, fuenteNormal).Width) / 2, y);
            };

            try
            {
                printDoc.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir cierre de caja: " + ex.Message);
            }
        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtMontoAjuste.Visible = true;
            label1.Visible = true;
            btnRegistrarMovimiento.Visible = true;
        }

        private void frmCaja_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
        }
    }
}
