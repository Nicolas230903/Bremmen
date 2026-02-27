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
    public partial class FrmEditarTexto : Form
    {
        public string Resultado { get; private set; }
        public FrmEditarTexto(string textoActual)
        {
            InitializeComponent();
            txtContenido.Text = textoActual;
        }

        private void FrmEditarTexto_Load(object sender, EventArgs e)
        {

        }


        private void btnOk_Click(object sender, EventArgs e)
        {
            Resultado = txtContenido.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
