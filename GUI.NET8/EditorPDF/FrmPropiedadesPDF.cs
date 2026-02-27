using BE.NET8.PlantillasPDF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI.NET8.EditorPDF
{
    public partial class FrmPropiedadesPDF : Form
    {
        private BaseBlock _block;
        private ColorDialog colorDlg = new ColorDialog();
        public FrmPropiedadesPDF(BaseBlock block)
        {
            InitializeComponent();
            _block = block;
            CargarDatos();
        }

        private void CargarDatos()
        {
            txtX.Text = _block.X.ToString();
            txtY.Text = _block.Y.ToString();
            txtWidth.Text = _block.Width.ToString();
            txtHeight.Text = _block.Height.ToString();

            if (_block is TextBlock tb)
            {
                txtTexto.Text = tb.Text;
                numFont.Value = tb.FontSize;
                btnColor.BackColor = ColorTranslator.FromHtml(tb.Color);
            }

            if (_block is LineBlock lb)
            {
                numThickness.Value = (decimal)lb.Thickness;
                btnColor.BackColor = ColorTranslator.FromHtml(lb.Color);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // posición y tamaño
            _block.X = float.Parse(txtX.Text);
            _block.Y = float.Parse(txtY.Text);
            _block.Width = float.Parse(txtWidth.Text);
            _block.Height = float.Parse(txtHeight.Text);

            // ---- TEXTO ----
            if (_block is TextBlock tb)
            {
                tb.Text = txtTexto.Text;
                tb.FontSize = (int)numFont.Value;
                tb.Color = ColorTranslator.ToHtml(btnColor.BackColor);
            }

            // ---- LÍNEA ----
            if (_block is LineBlock lb)
            {
                lb.Thickness = (int)numThickness.Value;
                lb.Color = ColorTranslator.ToHtml(btnColor.BackColor);
            }

            DialogResult = DialogResult.OK;
        }

        private void FrmPropiedadesPDF_Load(object sender, EventArgs e)
        {

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            colorDlg.Color = btnColor.BackColor;

            if (colorDlg.ShowDialog() == DialogResult.OK)
            {
                btnColor.BackColor = colorDlg.Color;
            }
        }
    }
}
