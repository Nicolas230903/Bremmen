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
    public partial class frm_ReportVentasPorCliente : Form
    {
        BLL_Venta gestor = new BLL_Venta();

        private DateTime fechaInicio;
        private DateTime fechaFin;
        private int clienteID;

        // Constructor que recibe las fechas y el Cliente_ID
        public frm_ReportVentasPorCliente(DateTime fechaInicio, DateTime fechaFin, int clienteID)
        {
            InitializeComponent();
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
            this.clienteID = clienteID; // Guardamos el Cliente_ID
        }

        DataTable dt;

        private void frm_ReportVentasPorCliente_Load(object sender, EventArgs e)
        {
            // Obtener los datos filtrados por fecha y Cliente_ID
            dt = gestor.VentasPorFechaYCliente(fechaInicio, fechaFin, clienteID); // Usar el método que incluya Cliente_ID
            dgvReportVentas.DataSource = null;
            dgvReportVentas.DataSource = dt;
        }
    }
}
