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
    public partial class md_Presentaciones : Form
    {
        public string PresentacionSeleccionada {  get; set; }
        public md_Presentaciones()
        {
            InitializeComponent();
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += md_Presentaciones_Shown;
        }



        private void md_Presentaciones_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += md_Presentaciones_Shown;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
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
            }

            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }

            if (keyData == Keys.D1 || keyData == Keys.NumPad1)
            {
                btnUnidad.PerformClick();
                return true; // ENTER = Agregar producto
            }
            else if (keyData == Keys.D2 || keyData == Keys.NumPad2)
            {
                bntX10.PerformClick();
                return true; // ENTER = Agregar producto
            }
            else if (keyData == Keys.D3 || keyData == Keys.NumPad3)
            {
                btnX20.PerformClick(); // Buscar producto / comprobante
                return true;
            }
            else if (keyData == Keys.D4 || keyData == Keys.NumPad4)
            {
                btnX25.PerformClick();
                return true; // ENTER = Agregar producto
            }
            else if (keyData == Keys.D5 || keyData == Keys.NumPad5)
            {
                btnX50.PerformClick(); // Finalizar y guardar presupuesto
                return true;
            }else if(keyData == Keys.D6 || keyData == Keys.NumPad6)
            {
                btnX100.PerformClick();
                return true;
            }else if( keyData == Keys.D7 || keyData == Keys.NumPad7)
            {
                btnXBulto.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void btnUnidad_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "XUnidad";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void bntX10_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "X10";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnX20_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "X20";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnX25_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "X25";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnX50_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "X50";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnX100_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "X100";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnXBulto_Click(object sender, EventArgs e)
        {
            PresentacionSeleccionada = "XBulto";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void md_Presentaciones_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
