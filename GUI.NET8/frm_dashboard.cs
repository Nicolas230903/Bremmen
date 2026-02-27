using BLL.Negocio;
using Markbal.Modales;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using BLL.Reportes;
using BE.Afip;
using BLL.AFIP;
using Markbal.Utilidades;
using BLL;
using System.Linq;
using DAL;
using System.Text;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Configuration;
using BE;
using QuestPDF.Fluent;
using GUI.NET8.EditorPDF;
using GUI.NET8;
using GUI.NET8.Modales;
using VACC;

namespace Markbal
{
    public partial class frm_dashboard : Form
    {
        BLL_Usuarios gestorUsuario = new BLL_Usuarios();

        private static Usuarios usuarioActual; //declaro una variable para almacenar el usuario actual
        private static Form formularioActivo = null; //declaro un formulario y lo dejo en null
        private static ToolStripMenuItem menuActivo = null; //lo mismo para el icono de menu q voy a seleccionar
        private Usuarios user;
        int IdRol = 0;


        private const int WM_NCHITTEST = 0x84;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOP = 12;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;


        private int sidebarWidth = 200; // Ancho máximo del menú desplegado
        private int sidebarMinWidth = 50; // Ancho mínimo del menú colapsado
        private bool sidebarExpanded = true; // Estado actual

        private System.Windows.Forms.Timer timerHora; // Actualiza la hora del dtp en tiempo real


        protected override void WndProc(ref Message m)
        {
            const int resizeAreaSize = 8; // píxeles sensibles al borde

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);

                if ((int)m.Result == 1) // HTCLIENT
                {
                    Point cursor = PointToClient(Cursor.Position);

                    if (cursor.X <= resizeAreaSize && cursor.Y <= resizeAreaSize)
                        m.Result = (IntPtr)HTTOPLEFT;
                    else if (cursor.X >= Width - resizeAreaSize && cursor.Y <= resizeAreaSize)
                        m.Result = (IntPtr)HTTOPRIGHT;
                    else if (cursor.X <= resizeAreaSize && cursor.Y >= Height - resizeAreaSize)
                        m.Result = (IntPtr)HTBOTTOMLEFT;
                    else if (cursor.X >= Width - resizeAreaSize && cursor.Y >= Height - resizeAreaSize)
                        m.Result = (IntPtr)HTBOTTOMRIGHT;
                    else if (cursor.X <= resizeAreaSize)
                        m.Result = (IntPtr)HTLEFT;
                    else if (cursor.X >= Width - resizeAreaSize)
                        m.Result = (IntPtr)HTRIGHT;
                    else if (cursor.Y <= resizeAreaSize)
                        m.Result = (IntPtr)HTTOP;
                    else if (cursor.Y >= Height - resizeAreaSize)
                        m.Result = (IntPtr)HTBOTTOM;
                }
                return;
            }

            base.WndProc(ref m);
        }

        public frm_dashboard(Usuarios objusuario)
        {

            InitializeComponent();

            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            dtpFecha.ShowUpDown = true;
            dtpFecha.Value = DateTime.Now;

            // Timer para que la hora se actualice en tiempo real cada segundo
            timerHora = new System.Windows.Forms.Timer(this.components);
            timerHora.Interval = 1000;
            timerHora.Tick += TimerHora_Tick;
            timerHora.Start();

            this.FormBorderStyle = FormBorderStyle.None;

            usuarioActual = objusuario; //le paso a obj el usuario actual
            this.MouseDown += new MouseEventHandler(Form1_MouseDown);
            panel1.MouseDown += new MouseEventHandler(panel1_MouseDown);
            this.timer3.Interval = 10;
            this.KeyPreview = true;
            this.KeyDown += frm_dashboard_KeyDown; // ✅ esta línea es la clave
            this.ActiveControl = null;
            this.Shown += frm_dashboard_Shown;

            txtNroComp.KeyDown += txtNroComp_KeyDown;
            user = SessionManager.getPerfil();
            IdRol = user.IdRol;
            this.Padding = new Padding(6);
            this.MinimumSize = new Size(1200, 700);


        }

        // Importamos funciones de la API de Windows para mover el formulario
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void ConfigurarPermisosMenu()
        {
            if (IdRol == 0)
            {
                IconUsuario.Visible = true;
                iconCliente.Visible = true;
                iconMenuItem5.Visible = true;
                //iconMenuItem4.Visible = true;
                iconMenuItem3.Visible = true;
                iconServicioLocal.Visible = true;
                iconMenuItem1.Visible = true;
            }
            else
            {
                IconUsuario.Visible = false;
                iconCliente.Visible = true;
                iconMenuItem5.Visible = true;
                //iconMenuItem4.Visible = true;
                iconMenuItem3.Visible = true;
                iconServicioLocal.Visible = true;
                iconMenuItem1.Visible = false;
            }
        }

        private void frm_dashboard_Load(object sender, EventArgs e)
        {
            //this.timer1.Interval = 5000; // 5 segundos para comprobar el estado de los servicios (No tan rápido)
            //this.timer1.Tick += timer1_Tick_1; // Nuevo método para evitar la confusión
            //this.timer1.Start();

            //timer2.Interval = 60000; // cada 1 minuto (puedes ajustar)
            //timer2.Tick += (s, ev) =>
            //{
            //    if (estsis.AfipOnline())
            //    {
            //        EnviarPendientesAutomaticamente();
            //    }
            //};
            //timer2.Start();

            //EstadoServicios();

            lblUsuario.Text = usuarioActual.Nombre;
            ConfigurarPermisosMenu();
            GetProductos();

            if (dtgvProductos.Columns.Contains("Producto_ID")) // Verificar si existe la columna
            {
                dtgvProductos.Columns["Producto_ID"].Visible = false;
            }
            dtgvProductos.Columns[4].Visible = false;
            dtgvProductos.Columns[6].Visible = false;
            dtgvProductos.Columns[9].Visible = false;
            dtgvProductos.Columns[9].Visible = false;
            dtgvProductos.Columns[10].Visible = false;
            dtgvProductos.Columns[11].Visible = false;
            dtgvProductos.Columns[12].Visible = false;
            dtgvProductos.Columns[13].Visible = false;
            dtgvProductos.Columns[14].Visible = false;
            dtgvProductos.Columns[23].Visible = false;
            dtgvProductos.Columns[15].Visible = false;


            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;

            //GetStockMinimo();
            //GetFacturasPendientes();
        }
        EstadoSistema estsis = new EstadoSistema();

        BLL_Reportes reportes = new BLL_Reportes();

        //void GetStockMinimo()
        //{

        //    DataTable dt = reportes.GetStockMinimo();

        //    dgvStockMinimo.DataSource = dt;
        //}

        void EstadoServicios(bool sincronizando = false)
        {

            //EstadoServidor estado = estsis.VerificarServidor();

            // Si se está sincronizando, mostramos el mensaje correspondiente
            //if (sincronizando)
            //{
            //    lblServidor.Text = "⏳ Sincronizando datos...";
            //    lblServidor.ForeColor = Color.Orange;
            //}
            //else
            //{
            //    lblServidor.Text = estado.Mensaje;

            //    if (estado.CentralOnline)
            //        lblServidor.ForeColor = Color.Green;
            //    else if (!estado.CentralOnline && estado.LocalOnline)
            //        lblServidor.ForeColor = Color.Orange;
            //    else
            //        lblServidor.ForeColor = Color.Red;
            //}

            // Estado de AFIP
            //bool afipOk = estsis.AfipOnline();
            //lblAfip.Text = afipOk ? "OK" : "ERROR";
            //lblAfip.ForeColor = afipOk ? Color.Green : Color.Red;
        }

        //void GetFacturasPendientes()
        //{
        //    DataTable dt = reportes.GetFacPend();
        //    dgvFacturasPendientes.DataSource = dt;

        //    if (!dgvFacturasPendientes.Columns.Contains("Seleccionar"))
        //    {
        //        DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
        //        chk.Name = "Seleccionar";
        //        chk.HeaderText = "✔";
        //        chk.Width = 50;
        //        chk.ReadOnly = false; // 👈 importante
        //        dgvFacturasPendientes.Columns.Insert(0, chk);
        //    }

        //    // 👇 asegurate que el grid y la columna permitan edición
        //    dgvFacturasPendientes.ReadOnly = false;
        //    dgvFacturasPendientes.Columns["Seleccionar"].ReadOnly = false;

        //    foreach (DataGridViewRow row in dgvFacturasPendientes.Rows)
        //    {
        //        row.Cells["Seleccionar"].Value = false;
        //    }

        //}

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void guna2ControlBox3_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Maximized;

            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        //para minimizar la pestaña
        private void guna2ControlBox2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        private void cLIENTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmClientes());

        }

        //APARTIR DE ACA ARRANCO CON LOS METODOS PARA ABRIR LOS FORMUALRIOS!!!!!!!!!

        private void PintarSubItems(ToolStripMenuItem menu, bool activo)
        {
            foreach (ToolStripItem item in menu.DropDownItems)
            {
                if (item is ToolStripMenuItem subItem)
                {
                    subItem.BackColor = activo ? Color.Yellow : Color.Yellow;
                    subItem.ForeColor = Color.Black;
                    subItem.Font = new Font(subItem.Font,
                        activo ? FontStyle.Bold : FontStyle.Regular);

                    // 🔁 Si tiene sub-sub items
                    if (subItem.DropDownItems.Count > 0)
                        PintarSubItems(subItem, activo);
                }
            }
        }

        private void AbrirFormulario(ToolStripMenuItem menu, Form formulario)
        {

            // 🔹 Restaurar el color del menú activo anterior
            if (menuActivo != null)
            {
                menuActivo.BackColor = Color.Yellow;
                menuActivo.ForeColor = Color.Black;
                menuActivo.Font = new Font(menuActivo.Font, FontStyle.Regular);

                // 🔹 Si el anterior tenía padre, también restauramos el color del padre
                if (menuActivo.OwnerItem is ToolStripMenuItem padreAnterior)
                {
                    padreAnterior.BackColor = Color.Yellow;
                    padreAnterior.ForeColor = Color.Black;
                    padreAnterior.Font = new Font(padreAnterior.Font, FontStyle.Regular);
                }
            }


            menuActivo = menu;

            if (menuActivo != null)
            {
                menuActivo.BackColor = Color.Yellow; // Amarillo resalte
                menuActivo.ForeColor = Color.Black;
                menuActivo.Font = new Font(menuActivo.Font, FontStyle.Bold);

                PintarSubItems(menuActivo, true);

                if (menuActivo.OwnerItem is ToolStripMenuItem menuPadre)
                {
                    menuPadre.BackColor = Color.Yellow; // Amarillo más suave
                    menuPadre.ForeColor = Color.Black;
                    menuPadre.Font = new Font(menuPadre.Font, FontStyle.Bold);
                }
            }


            if (formularioActivo != null)
            {
                if (formularioActivo is IconfirmarSalida confirmar)
                {
                    if (!confirmar.PuedeCerrar())
                        return; // ❌ cancela el cambio de formulario
                }

                formularioActivo.Close();

            }

            formularioActivo = formulario;
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            txtNroComp.Visible = false;
            lblBusqueda.Visible = false;
            dtgvProductos.Visible = false;
            panel4.Controls.Add(formulario);

            formulario.BringToFront();
            formulario.Show();
        }

        private void iconMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private void iconMenuItem5_Click(object sender, EventArgs e)
        {

        }

        private void registrarPresupuestoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SessionManager.CajaAcutalID <= 0)
            {
                var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
                                             "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    frmCaja formCaja = new frmCaja();
                    formCaja.ShowDialog();

                    if (SessionManager.CajaAcutalID <= 0)
                    {
                        // Si sigue sin abrir, no permito venta
                        return;
                    }
                }
                else
                {
                    return; // Cancela la venta
                }
            }

            AbrirFormulario((ToolStripMenuItem)sender, new frm_Presupuesto(usuarioActual));
        }

        //private void cLIENTESMINORISTASToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    AbrirFormulario((ToolStripMenuItem)sender, new frm_ClienteMinorista());

        //}

        private void verDetalleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmDetalleComprobantes("Tickets"));

        }

        private void cUENTAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmCuentaCorienteCliente());
        }

        private void IconUsuario_Click(object sender, EventArgs e)
        {
        }

        private void registrarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SessionManager.Logout();

            frm_Login frmLogin = new frm_Login();
            frmLogin.Show();

            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconCompra_Click(object sender, EventArgs e)
        {


        }

        private void iconMenuItem3_Click(object sender, EventArgs e)
        {

        }

        private void iconServicioLocal_Click(object sender, EventArgs e)
        {


        }

        private void iconMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void verDetalleToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            //AbrirFormulario((ToolStripMenuItem)sender, new frm_DetallesPrespuestos("Facturas"));
            AbrirFormulario((ToolStripMenuItem)sender, new FrmDetalleComprobantes("Facturas"));
        }

        private void crearCompraToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void detallesDeComprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_DetalleCompras());
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, 0xA1, 0x2, 0);
            }
        }

        private void rECIBOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frm_Recibo());
        }

        private void btnCerrarSession_Click(object sender, EventArgs e)
        {

            SessionManager.Logout();

            frm_Login frmLogin = new frm_Login();
            frmLogin.Show();

            this.Close();

        }

        private BindingSource bindingSource = new BindingSource();

        void GetProductos()
        {
            BLL_Productos productosBLL = new BLL_Productos();
            DataTable dt = productosBLL.GetProdcutosActivos();
            bindingSource.DataSource = dt;
            dtgvProductos.DataSource = bindingSource;
        }
        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtNroComp.Text.Trim();

            if (bindingSource.DataSource is DataTable dt)
            {
                if (string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    bindingSource.RemoveFilter();
                    return;
                }

                List<string> condiciones = new List<string>();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        condiciones.Add($"{col.ColumnName} LIKE '%{textoBusqueda}%'");
                    }
                    else if (col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.DataType == typeof(double))
                    {
                        if (decimal.TryParse(textoBusqueda, out decimal numericValue))
                        {
                            condiciones.Add($"{col.ColumnName} = {numericValue}");
                        }
                    }
                }

                if (condiciones.Count > 0)
                {
                    bindingSource.Filter = string.Join(" OR ", condiciones);
                }
                else
                {
                    bindingSource.RemoveFilter();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                AbrirFormulario(null, new fmr_Inicio());
                return true;
            }
            else if (keyData == Keys.F2)
            {
                if (SessionManager.CajaAcutalID <= 0)
                {
                    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
                                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        frmCaja formCaja = new frmCaja();
                        formCaja.ShowDialog();

                        if (SessionManager.CajaAcutalID <= 0)
                        {
                            // Si sigue sin abrir, no permito venta
                            return false;
                        }
                    }
                    else
                    {
                        return false; // Cancela la venta
                    }
                }
                AbrirFormulario(null, new frm_Presupuesto(usuarioActual));
                return true;
            }
            else if (keyData == Keys.F3)
            {
                AbrirFormulario(null, new frm_Productos());
                return true;
            }
            else if (keyData == Keys.F5)
            {
                AbrirFormulario(null, new frm_Clientes());
                return true;
            }
            else if (keyData == Keys.F4)
            {
                AbrirFormulario(null, new FrmVentas("Credito"));
                return true;
            }

            if (keyData == Keys.Escape)
            {
                if (this.menuStrip2 != null)
                {
                    this.menuStrip2.Focus();
                    SendKeys.SendWait("%");
                    return true;
                }
            }

            if (keyData == Keys.F8)
            {
                Frm_ReimprimirBarras frm = new Frm_ReimprimirBarras();
                frm.ShowDialog();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void txtNroComp_TextChanged_1(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void frm_dashboard_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // ningún control con foco
            txtNroComp.Focus();
        }

        private void txtNroComp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AplicarFiltroGlobal();
                e.Handled = true;    // evita el beep
                e.SuppressKeyPress = true;
            }
        }

        private void iconServicioLocal_Click_2(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new fmr_Inicio());
        }

        //private void pRESUPUESTOSToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    AbrirFormulario((ToolStripMenuItem)sender, new frm_Presupuesto2());

        //}

        private void nOTADECREDITOToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cAJAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frmCaja());
        }

        private void uSUARIOSToolStripMenuItem_Click(object sender, EventArgs e)
        {

            AbrirFormulario((ToolStripMenuItem)sender, new frm_Usuarios());
        }

        private void rUBROSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_Rubros());
        }

        private void pRODUCTOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frm_Productos());
        }

        private void rECIBODEPAGOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}
            AbrirFormulario((ToolStripMenuItem)sender, new frm_Recibo());
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void fACTURACONTADOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}

            //AbrirFormulario((ToolStripMenuItem)sender, new frm_Venta("Contado"));
            AbrirFormulario((ToolStripMenuItem)sender, new FrmVentas("Contado"));

        }

        private void fACTURACREDITOToolStripMenuItem_Click(object sender, EventArgs e)
        {

            //AbrirFormulario((ToolStripMenuItem)sender, new frm_Venta("Credito"));
            AbrirFormulario((ToolStripMenuItem)sender, new FrmVentas("Credito"));

        }

        private void nCCONTADOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}

            AbrirFormulario((ToolStripMenuItem)sender, new FrmNotaCredito("Contado"));

        }

        private void nCCREDITOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //AbrirFormulario((ToolStripMenuItem)sender, new frm_NotaCredito("Credito"));
            AbrirFormulario((ToolStripMenuItem)sender, new FrmNotaCredito("Credito"));

        }

        private void nDCONTADOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //    if (SessionManager.CajaAcutalID <= 0)
            //    {
            //        var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                     "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //        if (result == DialogResult.Yes)
            //        {
            //            frmCaja formCaja = new frmCaja();
            //            formCaja.ShowDialog();

            //            if (SessionManager.CajaAcutalID <= 0)
            //            {
            //                // Si sigue sin abrir, no permito venta
            //                return;
            //            }
            //        }
            //        else
            //        {
            //            return; // Cancela la venta
            //        }
            //    }

            AbrirFormulario((ToolStripMenuItem)sender, new FrmNotaDebito("Contado"));

        }

        private void nDCREDITOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}

            AbrirFormulario((ToolStripMenuItem)sender, new FrmNotaDebito("Credito"));
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_Empresa());
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_Proveedores());
        }

        private void cOMPRACONTADOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}
            AbrirFormulario((ToolStripMenuItem)sender, new FrmCompras("Contado"));

        }

        private void cOMPRACREDITOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}

            //AbrirFormulario((ToolStripMenuItem)sender, new frm_Compras("Credito"));
            AbrirFormulario((ToolStripMenuItem)sender, new FrmCompras("Credito"));
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmCuentaCorrienteProveedor());

        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            //if (SessionManager.CajaAcutalID <= 0)
            //{
            //    var result = MessageBox.Show("No hay una caja abierta. ¿Desea abrir una ahora?",
            //                                 "Abrir Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //    if (result == DialogResult.Yes)
            //    {
            //        frmCaja formCaja = new frmCaja();
            //        formCaja.ShowDialog();

            //        if (SessionManager.CajaAcutalID <= 0)
            //        {
            //            // Si sigue sin abrir, no permito venta
            //            return;
            //        }
            //    }
            //    else
            //    {
            //        return; // Cancela la venta
            //    }
            //}
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_ReciboPago());
        }

        private void vENTASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Ventas"));

        }

        private void gANANCIASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Ganancias"));
        }

        private void cOMPRASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Compras"));
        }

        private void cHEQUESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frm_Cheques(usuarioActual.NombreUsuario));
        }

        private void sTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("StockActual"));
        }

        private void vALORINVENTARIOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("ValorInventario"));
        }

        private void mASVENDIDOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("StockMasVendido"));

        }

        private void sTOCKMINIMOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("StockMin"));

        }

        private void mOVIMIENTOSSTOCKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("MovStock"));
        }

        private void mOVIMIENTOSCAJAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("MovCaja"));
        }

        private void aRQUEOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Caja"));
        }

        private void eSTADORESULTADOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("EstadoRes"));

        }

        private void lIBROIVAVENTASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("IvaVentas"));

        }

        private void lIBROIVACOMPRASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("IvaCompras"));
        }

        private void rEPORTEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Mensual"));
        }

        private void mARGENPORPRODUCTOToolStripMenuItem_Click(object sender, EventArgs e)
        {

            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("BrutoProd"));

        }

        private void rESUMENDIARIOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Resumen"));

        }

        private void bALANCECLIENTEPROVEEDORToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Balance"));

        }

        BLL_Venta ventabll = new BLL_Venta();
        //private void btnEnviar_Click(object sender, EventArgs e)
        //{
        //    var seleccionadas = new List<Venta>();

        //    foreach (DataGridViewRow row in dgvFacturasPendientes.Rows)
        //    {
        //        if (row.Cells["Seleccionar"].Value != null && (bool)row.Cells["Seleccionar"].Value)
        //        {
        //            // 🔹 Construyo el objeto Venta directamente desde el DGV
        //            var vt = new Venta
        //            {
        //                Venta_ID = Convert.ToInt32(row.Cells["Venta_ID"].Value),
        //                Cliente_ID = Convert.ToInt32(row.Cells["Cliente_ID"].Value),
        //                FechaRegisto = DateTime.Now,
        //                NroComrpobantes = row.Cells["NroComprobante"].Value.ToString(),
        //                Neto = Convert.ToDecimal(row.Cells["Neto"].Value),
        //                MontoIva = Convert.ToDecimal(row.Cells["MontoIva"].Value),
        //                Total = Convert.ToDecimal(row.Cells["Total"].Value),
        //                //Deposito = Convert.ToInt32(row.Cells["Deposito"].Value),
        //                TipoVenta = row.Cells["TipoVenta"].Value.ToString(),
        //                CodCliente = row.Cells["Codigo"].Value.ToString()
        //            };

        //            seleccionadas.Add(vt);
        //        }
        //    }

        //    if (seleccionadas.Count == 0)
        //    {
        //        MessageBox.Show("Seleccione al menos una factura para enviar.");
        //        return;
        //    }

        //    // 🔹 Recorro las facturas seleccionadas
        //    foreach (var venta in seleccionadas)
        //    {
        //        // Traigo el detalle desde la DB
        //        DataTable detalle = ventabll.OtenerDetalleVenta(venta.Venta_ID);

        //        if (venta.TipoVenta == "Contado")
        //        {
        //            using (var modal = new md_formaPago("PENDIENTE", venta, detalle))
        //            {
        //                if (modal.ShowDialog() == DialogResult.OK)
        //                {

        //                    var row = dgvFacturasPendientes.Rows
        //                    .Cast<DataGridViewRow>()
        //                    .FirstOrDefault(r => Convert.ToInt32(r.Cells["Venta_ID"].Value) == venta.Venta_ID);

        //                    if (row != null)
        //                        dgvFacturasPendientes.Rows.Remove(row);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            // 👉 Acá ya tenés cabecera (venta) + detalle (detalle)
        //            md_formaPago envio = new md_formaPago("FCA", venta, detalle);

        //            var result = envio.FacturaAfipA(venta.Venta_ID);
        //            if (result == "Valido")
        //            {
        //                ventabll.ConfirmarVenta(venta.Venta_ID, venta.CodCliente);

        //                FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

        //                FacturaTicket factura = TicketBLL.ObtenerFactura(venta.Venta_ID);

        //                FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

        //                printer.Imprimir();

        //                var row = dgvFacturasPendientes.Rows
        //                .Cast<DataGridViewRow>()
        //                .FirstOrDefault(r => Convert.ToInt32(r.Cells["Venta_ID"].Value) == venta.Venta_ID);

        //                if (row != null)
        //                    dgvFacturasPendientes.Rows.Remove(row);
        //            }
        //            else
        //            {
        //                MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
        //                             "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            }

        //        }
        //    }
        //}
        private void RegistrarLogReenvio(string mensaje)
        {
            try
            {
                string rutaLog = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReenviosAFIP.log");

                string linea = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] {mensaje}";
                File.AppendAllText(rutaLog, linea + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
                // si no puede escribir el log, no detiene el proceso
            }
        }


        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void dToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void frm_dashboard_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {

        }



        private void btnHamburguesa_Click(object sender, EventArgs e)
        {
            sidebarExpanded = !sidebarExpanded;
            this.timer3.Start();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            //EstadoServicios();
        }

        private void TimerHora_Tick(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Now;
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            // Aumentamos el "paso" (step) a 30 o 40 píxeles para acelerar la animación.
            int step = 40;

            if (sidebarExpanded)
            {
                // ➡️ EXPANDIR
                if (panel2.Width < sidebarWidth)
                {
                    int remainingWidth = sidebarWidth - panel2.Width;
                    int move = Math.Min(step, remainingWidth);

                    panel2.Width += move;
                }

                // Si ya llegamos o pasamos el límite, paramos el Timer.
                if (panel2.Width >= sidebarWidth)
                {
                    panel2.Width = sidebarWidth; // Asegura el valor exacto final
                    this.timer3.Stop();

                    // Llama a la función para restaurar el texto del menú
                    AlternarTextoMenu(true);
                    panel4.Refresh(); // Fuerza el repintado del contenido principal para evitar artefactos
                }
            }
            else
            {
                // ⬅️ COLAPSAR

                // Llama a la función para ocultar el texto inmediatamente al colapsar
                AlternarTextoMenu(false);

                if (panel2.Width > sidebarMinWidth)
                {
                    int remainingWidth = panel2.Width - sidebarMinWidth;
                    int move = Math.Min(step, remainingWidth);

                    panel2.Width -= move;
                }

                // Si ya llegamos o bajamos del límite, paramos el Timer.
                if (panel2.Width <= sidebarMinWidth)
                {
                    panel2.Width = sidebarMinWidth; // Asegura el valor exacto final
                    this.timer3.Stop();
                    panel4.Refresh(); // Fuerza el repintado del contenido principal para evitar artefactos
                }
            }
        }
        // Función para ocultar/mostrar el texto del menú cuando se colapsa/expande
        private void AlternarTextoMenu(bool expandido)
        {
            if (expandido)
            {
                // Mostrar texto (Modificar según tus ToolStripItems. Usamos TextImageRelation.ImageBeforeText)
                IconUsuario.Text = "USUARIOS";
                iconCliente.Text = "CLIENTES";
                iconMenuItem2.Text = "PROVEEDORES";
                iconMenuItem5.Text = "PRODUCTOS";
                iconCompra.Text = "COMPRAS";
                //iconMenuItem4.Text = "TICKET";
                iconMenuItem3.Text = "VENTAS";
                iconServicioLocal.Text = "INICIO";
                iconMenuItem1.Text = "REPORTES";

                // Oculta el PictureBox del logo si no cabe
                // pictureBox1.Visible = true; 
            }
            else
            {
                // Ocultar texto
                IconUsuario.Text = "";
                iconCliente.Text = "";
                iconMenuItem2.Text = "";
                iconMenuItem5.Text = "";
                iconCompra.Text = "";
                //iconMenuItem4.Text = "";
                iconMenuItem3.Text = "";
                iconServicioLocal.Text = "";
                iconMenuItem1.Text = "";

                // Oculta el PictureBox del logo
                // pictureBox1.Visible = false; // Puedes descomentar si lo deseas
            }
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmListaPrecios());

        }

        private void toolStripMenuItem10_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_Empresa());
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_MercadoPagoConf());
        }

        private void toolStripMenuItem12_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_Whatsapp());
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_AfipConfig());
        }

        private void toolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            //AbrirFormulario((ToolStripMenuItem)sender, new EditorForm());
        }

        private async void btnTestIA_Click(object sender, EventArgs e)
        {

            string apiKey = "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";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                var json = new JObject
                {
                    ["model"] = "gpt-4.1-mini",
                    ["input"] = "Decime 'OK' si estoy conectado desde C# .NET Framework"
                };

                var content = new StringContent(json.ToString(), Encoding.UTF8, "application/json");

                var response = await client.PostAsync("https://api.openai.com/v1/responses", content);
                var result = await response.Content.ReadAsStringAsync();

                MessageBox.Show(result);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //var doc = new RenderPlantilla();

            //string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            //    "Prueb_drag&drop.pdf");

            //doc.GeneratePdf(ruta);

            //MessageBox.Show($"PDF Guardado correctametne en {ruta}");
        }

        private void transparentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmVendedores());
        }

        private void cTACORRIENTEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmCuentaCorrienteRevendedor());
        }

        private void toolStripMenuItem6_Click_1(object sender, EventArgs e)
        {
            md_ImportarPedido mdpedido = new md_ImportarPedido();
            mdpedido.Show();
        }

        private void toolStripMenuItem8_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Vendedores"));
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Revendedores"));
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("DeudaRevendedor"));
        }

        private void mORADORESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Moradores"));
        }

        private void tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("TotalMoradores"));
        }

        private void pRODUCTOSPORDEPOSITOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("ProductosDeposito"));
        }

        private void toolStripMenuItem16_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new Frm_Deposito());
        }

        private void toolStripMenuItem17_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("ComisionRecibos"));
        }

        private void iconCliente_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItem18_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmStock());
        }

        private void toolStripMenuItem19_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("Gastos"));
        }

        private void toolStripMenuItem20_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmGastos());
        }

        private void toolStripMenuItem21_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmCuentaCorrienteGastos());
        }

        private void toolStripMenuItem22_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmVentas("Contado"));
        }

        private void vALORINVENTARIOToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("ValorInventario"));

        }

        private void toolStripMenuItem23_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new FrmReportes("ComisionRecibos"));
        }
    }
}
