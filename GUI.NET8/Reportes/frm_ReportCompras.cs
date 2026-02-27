using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace Markbal.Reportes
{
    public partial class frm_ReportCompras : Form
    {

        BLL_Compra gestor = new BLL_Compra();
        private DateTime fechaInicio;
        private DateTime fechaFin;

        // Constructor que recibe las fechas
        public frm_ReportCompras(DateTime fechaInicio, DateTime fechaFin)
        {
            InitializeComponent();
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
        }

      
        DataTable dt;

        //private void frm_ReportCompras_Load(object sender, EventArgs e)
        //{
        //    // Ahora que tenemos las fechas, podemos usarlo para obtener las compras
        //    dt = gestor.ComprasPorFecha(fechaInicio, fechaFin); // Asegúrate de que el método de la clase BLL_Compra use estas fechas
        //    dgvReportVentas.DataSource = null;
        //    dgvReportVentas.DataSource = dt;
        //}
    }
}
