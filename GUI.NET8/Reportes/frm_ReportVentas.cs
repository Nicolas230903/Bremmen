using BLL;
using BLL.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Markbal.Reportes
{
    public partial class frm_ReportVentas : Form
    {
        BLL_Venta gestor = new BLL_Venta();

        private DateTime fechaInicio;
        private DateTime fechaFin;

        // Constructor que recibe las fechas
        public frm_ReportVentas(DateTime fechaInicio, DateTime fechaFin)
        {
            InitializeComponent();
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
        }


        DataTable dt;

        private void frm_ReportVentas_Load(object sender, EventArgs e)
        {
            // Ahora que tenemos las fechas, podemos usarlo para obtener las compras
            dt = gestor.ventasPorFecha(fechaInicio, fechaFin); // Asegúrate de que el método de la clase BLL_Compra use estas fechas
            dgvReportVentas.DataSource = null;
            dgvReportVentas.DataSource = dt;
        }
    }
}
