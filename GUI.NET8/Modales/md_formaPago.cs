using BE;
using BE.Afip;
using BE.Entidades;
using BLL.AFIP;
using BLL.Negocio;
using BLL.Compras;
using Markbal.Utilidades;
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
using System.Globalization;
using System.Runtime.InteropServices;
using Service;
using BE.Compras;
using BLL;
using static BE.Afip.AfipFacturaRequest;
using DAL;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using BE.MercadoPago;
using BLL.MercadoPago;

namespace Markbal.Modales
{
    public partial class md_formaPago : Form
    {
        private IOperacion _operacion;
        private string _tipo;
        private DataTable _detalle;
        private decimal Total;
        private decimal Restante;

        private int _ultimaVentaID;
        private decimal _ultimoTotal;
        private decimal _ultimoPagadoEfectivo;
        private decimal _ultimoVuelto;

        Color colorFoco = Color.White;
        Color colorNormal = Color.FromArgb(74, 144, 226);


        private decimal montoBase; 
        int VentaID;
        int NCId;
        int NDId;
        int CompraID;
        int RCid;
        int RPId;

        FormaPago fp = new FormaPago();
        private BLL_Venta ventaBLL = new BLL_Venta();
        BLL_NotasCredito ncbll = new BLL_NotasCredito();
        BLL_NotaDebito ndBll = new BLL_NotaDebito();
        BLL_Compras cpBll = new BLL_Compras();
        BLL_Recibo rcBll = new BLL_Recibo();
        BLL_ReciboPago rpBll = new BLL_ReciboPago();
        BLL_AfipConfig bllAfip = new BLL_AfipConfig();

        List<AfipIvaDetalle> gruposIva = new List<AfipIvaDetalle>();


        #region General
        public md_formaPago(string tipo, IOperacion operacion, DataTable detalle)
        {
            InitializeComponent();


            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += md_formaPago_Shown;


            _operacion = operacion;
            _detalle = detalle;
            _tipo = tipo;

            Total = operacion.Importe;
            Restante = Total;
            montoBase = Total;


            txtMontoIngresado.Text = montoBase.ToString("N2", new CultureInfo("es-AR"));

            txtMontoTotal.Text = Total.ToString("N2", new CultureInfo("es-AR"));
            txtRestante.Text = Total.ToString("N2", new CultureInfo("es-AR"));
            txtVuelto.Text = "0,00";
        }
        private DateTime _ultimoEnter = DateTime.MinValue;

        private IEnumerable<System.Windows.Forms.Control> GetAllControls(System.Windows.Forms.Control container)
        {
            foreach (System.Windows.Forms.Control c in container.Controls)
            {
                yield return c;
                foreach (System.Windows.Forms.Control child in GetAllControls(c))
                    yield return child;
            }
        }

        private bool EsVisibleEnPantalla(System.Windows.Forms.Control ctrl)
        {
            if (!ctrl.Visible) return false;
            System.Windows.Forms.Control parent = ctrl.Parent;
            while (parent != null)
            {
                if (!parent.Visible)
                    return false;
                parent = parent.Parent;
            }
            return true;
        }

        private void MoverDireccion(System.Windows.Forms.Control actual, Direccion dir)
        {
            var todos = GetAllControls(this)
                .Where(c => EsVisibleEnPantalla(c) && c.Enabled && c.CanSelect && !(c is System.Windows.Forms.Button) && !(c is System.Windows.Forms.DataGridView))
                .ToList();

            var actualPos = actual.PointToScreen(System.Drawing.Point.Empty);
            System.Windows.Forms.Control candidato = null;
            double mejorDistancia = double.MaxValue;

            foreach (var c in todos)
            {
                if (c == actual) continue;
                var pos = c.PointToScreen(System.Drawing.Point.Empty);
                double dx = pos.X - actualPos.X;
                double dy = pos.Y - actualPos.Y;

                switch (dir)
                {
                    case Direccion.Izquierda:
                        if (dx < 0 && Math.Abs(dy) < actual.Height * 1.2)
                        {
                            double dist = Math.Sqrt(dx * dx + dy * dy);
                            if (dist < mejorDistancia)
                            {
                                mejorDistancia = dist;
                                candidato = c;
                            }
                        }
                        break;

                    case Direccion.Derecha:
                        if (dx > 0 && Math.Abs(dy) < actual.Height * 1.2)
                        {
                            double dist = Math.Sqrt(dx * dx + dy * dy);
                            if (dist < mejorDistancia)
                            {
                                mejorDistancia = dist;
                                candidato = c;
                            }
                        }
                        break;


                }
            }

            if (candidato != null)
                candidato.Focus();
        }

        private enum Direccion { Izquierda, Derecha, Arriba, Abajo }

        private DateTime _ultimoEscape = DateTime.MinValue;

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            System.Windows.Forms.Control ctrl = this.ActiveControl;
            if (ctrl == null) return base.ProcessCmdKey(ref msg, keyData);

            // ❌ No entrar en botones ni grillas
            if (ctrl is System.Windows.Forms.Button || ctrl is System.Windows.Forms.DataGridView)
                return base.ProcessCmdKey(ref msg, keyData);

            // ✅ Mantener ↑ ↓ en ComboBox
            if (ctrl is System.Windows.Forms.ComboBox)
            {
                if (keyData == Keys.Up || keyData == Keys.Down)
                    return base.ProcessCmdKey(ref msg, keyData);
            }

            // 🔹 Navegación con flechas entre campos principales
            if (keyData == Keys.Right || keyData == Keys.Left)
            {
                var controlesNavegables = new List<Control> { cmbFormaPago, txtMontoIngresado, cmbCuotas, txtCupon }
                    .Where(c => c.Visible && c.Enabled)
                    .ToList();

                var actual = this.ActiveControl;

                if (actual.Parent is ComboBox && !(actual is ComboBox))
                    actual = actual.Parent;

                int index = controlesNavegables.IndexOf(actual);
                if (index >= 0)
                {
                    int siguienteIndex = (keyData == Keys.Right)
                        ? (index + 1) % controlesNavegables.Count
                        : (index - 1 + controlesNavegables.Count) % controlesNavegables.Count;

                    var siguiente = controlesNavegables[siguienteIndex];
                    siguiente.Focus();

                    // 🔸 Efecto visual para TextBox
                    if (siguiente is TextBox txt)
                    {
                        txt.BackColor = Color.White;
                        txt.SelectAll();
                    }
                    // 🔸 Efecto visual para ComboBox
                    else if (siguiente is ComboBox cmb)
                    {
                        cmb.BackColor = Color.White;
                    }

                    return true;
                }
            }

            // 🔹 Mantener el resto de tus teclas (↑ ↓ Home, End, etc.)
            switch (keyData)
            {
                case Keys.Up:
                    MoverDireccion(ctrl, Direccion.Arriba);
                    return true;
                case Keys.Down:
                    MoverDireccion(ctrl, Direccion.Abajo);
                    return true;
            }


            if (keyData == Keys.Delete)
            {
                if (dgvPagos.CurrentRow != null)
                {
                    int index = dgvPagos.CurrentRow.Index;
                    if (index >= 0)
                    {
                        dgvPagos.Rows.RemoveAt(index);
                        RecalcularTotales();
                    }
                }
                return true;
            }

            if (keyData == Keys.Home)
            {
                this.Close();
                return true;
            }

            // 🔹 Si el foco está en txtMontoIngresado, solo ignorar los números 1–5
            if ((ActiveControl == txtMontoIngresado || ActiveControl == txtCupon) &&
             (keyData == Keys.D1 || keyData == Keys.NumPad1 ||
              keyData == Keys.D2 || keyData == Keys.NumPad2 ||
              keyData == Keys.D3 || keyData == Keys.NumPad3 ||
              keyData == Keys.D4 || keyData == Keys.NumPad4 ||
              keyData == Keys.D5 || keyData == Keys.NumPad5))
            {
                return base.ProcessCmdKey(ref msg, keyData); // permitir escribir números
            }


            // 🔹 Atajos para seleccionar forma de pago
            if (keyData == Keys.D1 || keyData == Keys.NumPad1)
            {
                cmbFormaPago.SelectedItem = "Efectivo";
                return true;
            }
            else if (keyData == Keys.D2 || keyData == Keys.NumPad2)
            {
                cmbFormaPago.SelectedItem = "Transferencia";
                return true;
            }
            else if (keyData == Keys.D3 || keyData == Keys.NumPad3)
            {
                cmbFormaPago.SelectedItem = "QR";
                return true;
            }
            else if (keyData == Keys.D4 || keyData == Keys.NumPad4)
            {
                cmbFormaPago.SelectedItem = "Débito";
                return true;
            }
            else if (keyData == Keys.D5 || keyData == Keys.NumPad5)
            {
                cmbFormaPago.SelectedItem = "Crédito";
                return true;
            }

            if (keyData == Keys.Enter)
            {
                var ahora = DateTime.Now;

                if ((ahora - _ultimoEnter).TotalMilliseconds <= 600)
                // doble Enter en menos de 300 ms
                {
                    // Acción del END
                    btnFinalizar.PerformClick();
                    _ultimoEnter = DateTime.MinValue; // resetea

                    MessageBox.Show("GENERADA CORRECTAMENTE");
                    this.Close();
                }
                else
                {
                    btnAgregar.PerformClick();
                    _ultimoEnter = ahora;
                }
                return true;
            }

            if (keyData == Keys.F5)
            {
                if (_tipo == "NC")
                {
                    FacturaTicketBLL TicketBLL = new FacturaTicketBLL();
                    FacturaTicket factura = TicketBLL.ObtenerNC(NCId);

                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                    printer.Imprimir();
                }
                else if (_tipo == "ND")
                {
                    FacturaTicketBLL TicketBLL = new FacturaTicketBLL();
                    FacturaTicket factura = TicketBLL.ObtenerND(NDId);

                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                    printer.Imprimir();
                }else if(_tipo == "FCB")
                {
                    if(_ultimaVentaID > 0)
                    {
                        bool tieneCAE = false;
                        try
                        {
                            // Consultamos si tiene CAE asociado
                            DataTable dt = ventaBLL.GetCAEInfo(_ultimaVentaID);
                            tieneCAE = dt.Rows.Count > 0 && !string.IsNullOrEmpty(dt.Rows[0]["CAE"].ToString());
                        }
                        catch
                        {
                            tieneCAE = false;
                        }

                        if (!tieneCAE)
                        {
                            var result = FacturaAfipB();
                            if(result == "Valido")
                            {
                                FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                                FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                printer.Imprimir();
                            }
                            else
                            {
                                MessageBox.Show("Error al enviar factura a AFIP.", "AFIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        FacturaTicketBLL TicketBLL = new FacturaTicketBLL();
                        FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                        FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                        printer.Imprimir();
                    }
                }
                else
                {
                    FacturaTicketBLL TicketBLL = new FacturaTicketBLL();
                    FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                    printer.Imprimir();
                }
                return true;
            }
            
            if (keyData == Keys.End)
            {
                btnFinalizar.PerformClick();
                return true; // ENTER = Agregar producto
            }
            

            if (keyData == Keys.Escape)
            {
                var ahora = DateTime.Now;

                // Si presiona dos veces Escape en menos de 600 ms → borrar todo
                if ((ahora - _ultimoEscape).TotalMilliseconds <= 600)
                {
                    // 🔹 Segunda vez: cerrar y borrar (o volver con limpieza)
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    _ultimoEscape = DateTime.MinValue; // resetea
                }
                else
                {
                    // 🔹 Primera vez: solo cerrar sin borrar
                    this.Close();
                    _ultimoEscape = ahora; // 👈 esto debe ir antes del return
                }

                return true;
            }


            if (keyData == Keys.F9)
            {
                if (_ultimaVentaID > 0)
                {
                    ImprimirTicket(_ultimaVentaID, _ultimoTotal, _ultimoPagadoEfectivo, _ultimoVuelto);
                    MessageBox.Show("Ticket reimpreso con éxito.", "Reimpresión",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No hay ticket previo para reimprimir.", "Aviso",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return true; // F9 = Reimprimir ticket
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void AplicarEventosFoco(System.Windows.Forms.Control parent)
        {
            foreach (System.Windows.Forms.Control ctrl in parent.Controls)
            {
                // 🔹 TextBox clásico
                if (ctrl is TextBox txt)
                {
                    if (txt.ReadOnly)
                    {
                        txt.TabStop = false;
                    }
                    else
                    {
                        txt.Enter += TextBox_Enter;
                        txt.Leave += TextBox_Leave;
                    }
                }

                // 🔹 Guna2TextBox
                else if (ctrl is Guna.UI2.WinForms.Guna2TextBox gunaTxt)
                {
                    if (gunaTxt.ReadOnly)
                    {
                        gunaTxt.TabStop = false;
                    }
                    else
                    {
                        gunaTxt.Enter += TextBox_Enter;
                        gunaTxt.Leave += TextBox_Leave;
                    }
                }

                // 🔹 ComboBox clásico
                else if (ctrl is ComboBox cmb)
                {
                    cmb.Enter += ComboBox_Enter;
                    cmb.Leave += ComboBox_Leave;
                }

                // 🔹 Guna2ComboBox
                else if (ctrl is Guna.UI2.WinForms.Guna2ComboBox gunaCmb)
                {
                    gunaCmb.Enter += ComboBox_Enter;
                    gunaCmb.Leave += ComboBox_Leave;
                }

                // 🔹 Si el control tiene subcontroles (Panel, GroupBox, etc.)
                if (ctrl.HasChildren)
                    AplicarEventosFoco(ctrl);
            }
        }


        private void ComboBox_Enter(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2ComboBox gunaCmb)
            {
                gunaCmb.FillColor = Color.White;
            }
            else if (sender is ComboBox cmb)
            {
                cmb.BackColor = Color.White;
            }
        }

        private void ComboBox_Leave(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2ComboBox gunaCmb)
            {
                gunaCmb.FillColor = colorNormal; // tu color celeste
            }
            else if (sender is ComboBox cmb)
            {
                cmb.BackColor = colorNormal;
            }
        }



        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox gunaTxt)
            {
                gunaTxt.FillColor = Color.White;
            }
            else if (sender is TextBox txt)
            {
                txt.BackColor = Color.White;
                txt.SelectAll();
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2TextBox gunaTxt)
            {
                gunaTxt.FillColor = colorNormal; // tu color celeste
            }
            else if (sender is TextBox txt)
            {
                txt.BackColor = colorNormal;
            }
        }


        private void md_formaPago_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;

            cmbFormaPago.Items.AddRange(new string[]
            {
                "Efectivo",
                "Transferencia",
                "QR",
                "POS / POSNET",
                "Débito",
                "Crédito",
                "Cheque Propio",
                "Cheque de Tercero"
            });

            cmbCuotas.Items.AddRange(new string[] { "1", "3"});
            cmbCuotas.Visible = false;

            dgvPagos.Columns.Add("FormaPago", "Forma de Pago");
            dgvPagos.Columns.Add("Monto", "Monto");
            dgvPagos.Columns.Add("CantidadCuotas", "Cuotas");
            dgvPagos.Columns.Add("ValorCuota", "Valor de cada cuota");
            dgvPagos.Columns.Add("Cupon", "Cupon");

            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.HeaderText = "Acción";
            btnEliminar.Name = "Eliminar";
            btnEliminar.Text = "❌";
            btnEliminar.UseColumnTextForButtonValue = true;
            btnEliminar.Width = 60;

            dgvPagos.Columns.Add(btnEliminar);

            // 🔹 Suscribir evento CellClick
            //dgvPagos.CellClick += dgvPagos_CellClick;
            AplicarEventosFoco(this);

        }

        private Dictionary<int, decimal> recargosCuotas = new Dictionary<int, decimal>
        {
            {1, 20m},     // 1 cuota = sin recargo
            {3, 20m},    // 3 cuotas = 10%
        };


        #endregion
        string cupon = "";
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbFormaPago.SelectedItem == null)
            {
                return;
            }

            if (!decimal.TryParse(txtMontoIngresado.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido");
                return;
            }

            string forma = cmbFormaPago.SelectedItem.ToString();
            decimal montoFinal = monto;
            decimal valorCuota = 0;

            // Si es crédito, aplicar recargo
            if (forma == "Crédito")
            {
                if (cmbCuotas.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione la cantidad de cuotas");
                    return;
                }

                int cuotas = int.Parse(cmbCuotas.SelectedItem.ToString());
                decimal recargo = recargosCuotas.ContainsKey(cuotas) ? recargosCuotas[cuotas] : 0m;
                cupon = txtCupon.Text;

                montoFinal = montoBase + (montoBase * recargo / 100); // aplica recargo solo aquí
                valorCuota = montoFinal / cuotas;

                dgvPagos.Rows.Add(
                    forma,                        // FormaPago
                    montoFinal.ToString("N2", new CultureInfo("es-AR")),  // Monto
                    cuotas.ToString(),            // CantidadCuotas
                    valorCuota.ToString("N2", new CultureInfo("es-AR")),   // ValorCuota
                    cupon
                );
            }
            else
            {
                if(forma == "Débito")
                {
                    cupon = txtCupon.Text;
                }

                dgvPagos.Rows.Add(forma, montoFinal.ToString("N2", new CultureInfo("es-AR")), "-", "-",cupon);
            }

            // 🔹 recalcular totales después de agregar
            RecalcularTotales();

            // limpiar inputs
            cmbFormaPago.SelectedIndex = -1;
            cmbCuotas.SelectedIndex = -1;
            txtMontoIngresado.Clear();
        }

       
        private void cmbFormaPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFormaPago.SelectedItem == null) return;

            string forma = cmbFormaPago.SelectedItem.ToString();
            if(forma == "POS / POSNET")
            {
                MessageBox.Show(
                    "Verificar Pago de POS",
                    "Pago POS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            if(forma == "QR")
            {
                MessageBox.Show(
                   "Verificar Pago de POS",
                   "Pago POS",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Information
               );
                
                
            }
            if (forma == "Crédito")
            {
                cmbCuotas.Visible = true;
                txtCupon.Visible= true;
            }
            else
            {
                cmbCuotas.Visible = false;
                txtCupon.Visible = false;
            }

            if(forma == "Débito")
            {
                txtCupon.Visible = true;
            }

            // 👇 Autocompletar monto con el Restante, no con el Total
            txtMontoIngresado.Text = Restante.ToString("N2", new CultureInfo("es-AR"));
        }

        decimal totalFinal = 0;
        decimal pagadoEfectivo = 0;
        bool tieneTransferencia = false;
        bool tarjeta = false;
        bool qrpost = false;
        private void btnFinalizar_Click(object sender, EventArgs e)
        {

            if (Restante > 0)
            {
                MessageBox.Show("El monto ingresado no cubre el total de la venta.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔹 CONFIRMACIÓN ANTES DE PROCESAR
                DialogResult confirmResult = MessageBox.Show(
                      "¿Deseas confirmar?",
                      "Confirmar venta",
                      MessageBoxButtons.YesNoCancel,       // ✅ Incluye Cancelar (ESC, X, retroceder)
                      MessageBoxIcon.Question,
                      MessageBoxDefaultButton.Button1      // ENTER = Sí
                  );

                // 🔸 Si no elige “Sí” explícitamente, se considera cancelado
                if (confirmResult != DialogResult.Yes)
                {
                    return;
                }

                if (_tipo == "RP")
                {
                    ReciboPago rp = (ReciboPago)_operacion;
                    decimal PrecioOriginalRp = _operacion.Importe;


                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;

                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if (metodo == "Débito")
                            tarjeta = true;

                        if (metodo == "Crédito")
                        {
                            tarjeta = true;            
                        }
                    }

                    _operacion.Importe = totalFinal;

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;

                    RPId = rpBll.InserReciboPago(rp, _detalle, SessionManager.CajaAcutalID);

                    if (RPId > 0)
                    {
                        foreach (DataGridViewRow row in dgvPagos.Rows)
                        {
                            decimal totalPendiente = Total;

                            string metodo = row.Cells["FormaPago"].Value.ToString();
                            decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                            // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                            decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                            fp = new FormaPago
                            {
                                Operacion_ID = RPId,  // o RCid, RPId, NDId, según el bloque
                                Metodo = metodo,
                                Cupon = row.Cells["Cupon"].Value.ToString(),
                                MontoIngresado = montoARegistrar,
                                MontoVenta = PrecioOriginalRp // o Total si es venta
                            };

                            if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                            {
                                fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                            }

                            string tipo;

                            if (_tipo == "RP")
                            {
                                tipo = "RECIBO PAGO";
                            }
                            else if (_tipo == "RC")
                            {
                                tipo = "RECIBO COBRANZA";
                            }
                            else if (_tipo == "COM")
                            {
                                tipo = "COMPRA";
                            }
                            else if (_tipo == "NC")
                            {
                                tipo = "NOTA CREDITO";
                            }
                            else if (_tipo == "ND")
                            {
                                tipo = "NOTA DEBITO";
                            }
                            else
                            {
                                tipo = "VENTA";
                            }

                            fp.Vuelto = 0;

                            ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                            totalPendiente -= montoARegistrar;
                            if (totalPendiente <= 0)
                                break;
                        }

                        DialogResult result = MessageBox.Show(
                                $"TOTAL: {Total:C}\nRecibo finalizado",
                                "Mensake",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );
                    }
                    else
                    {
                        MessageBox.Show("✅ La venta fue guardada localmente. " +
                                 "Será sincronizada con AFIP cuando vuelva la conexión al servidor central.",
                                 "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (_tipo == "RC")
                {
                    Recibo rc = (Recibo)_operacion;
                    decimal PrecioOriginalRc = _operacion.Importe;


                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;

                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if (metodo == "Débito")
                            tarjeta = true;

                        if (metodo == "Crédito")
                        {
                            tarjeta = true;
                        }
                    }

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;

                    RCid = rcBll.InsertRecibo(rc, _detalle, SessionManager.CajaAcutalID);

                    if (RCid > 0)
                    {
                        foreach (DataGridViewRow row in dgvPagos.Rows)
                        {
                            decimal totalPendiente = Total;

                            string metodo = row.Cells["FormaPago"].Value.ToString();
                            decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                            // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                            decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                            fp = new FormaPago
                            {
                                Operacion_ID = RCid,
                                Metodo = metodo,
                                MontoIngresado = montoARegistrar,
                                Cupon = row.Cells["Cupon"].Value.ToString(),
                                MontoVenta = PrecioOriginalRc
                            };

                            if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                            {
                                fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                            }

                            string tipo;


                            if (_tipo == "RC")
                            {
                                tipo = "RECIBO COBRANZA";
                            }
                            else if (_tipo == "COM")
                            {
                                tipo = "COMPRA";
                            }
                            else if (_tipo == "NC")
                            {
                                tipo = "NOTA CREDITO";
                            }
                            else if (_tipo == "ND")
                            {
                                tipo = "NOTA DEBITO";
                            }
                            else
                            {
                                tipo = "VENTA";
                            }

                            fp.Vuelto = 0;

                            ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                            totalPendiente -= montoARegistrar;
                            if (totalPendiente <= 0)
                                break;

                        }

                        DialogResult result = MessageBox.Show(
                                   $"TOTAL: {Total:C}\nRecibo finalizado",
                                   "Mensake",
                                   MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question
                               );
                    }
                    else
                    {
                        MessageBox.Show("✅ La venta fue guardada localmente. " +
                                 "Será sincronizada con AFIP cuando vuelva la conexión al servidor central.",
                                 "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (_tipo == "COM")
                {
                    Compra cp = (Compra)_operacion;
                    decimal PrecioOriginalCp = _operacion.Importe;

                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;

                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if (metodo == "Débito")
                            tarjeta = true;

                        if (metodo == "Crédito")
                        {
                            tarjeta = true;
                        }
                    }   

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;

                    CompraID = cpBll.InsertCompra(cp, _detalle);

                    if (CompraID > 0)
                    {
                        foreach (DataGridViewRow row in dgvPagos.Rows)
                        {
                            decimal totalPendiente = Total;

                            string metodo = row.Cells["FormaPago"].Value.ToString();
                            decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                            // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                            decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                            fp = new FormaPago
                            {
                                Operacion_ID = CompraID,
                                Metodo = metodo,
                                MontoIngresado = montoARegistrar,
                                Cupon = row.Cells["Cupon"].Value.ToString(),
                                MontoVenta = PrecioOriginalCp
                            };

                            if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                            {
                                fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                            }

                            string tipo;
                            if (_tipo == "COM")
                            {
                                tipo = "COMPRA";
                            }
                            else if (_tipo == "NC")
                            {
                                tipo = "NOTA CREDITO";
                            }
                            else if (_tipo == "ND")
                            {
                                tipo = "NOTA DEBITO";
                            }
                            else
                            {
                                tipo = "VENTA";
                            }

                            fp.Vuelto = 0;

                            ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                            totalPendiente -= montoARegistrar;
                            if (totalPendiente <= 0)
                                break;
                        }

                        cpBll.ConfirmarCompra(CompraID, cp.codigo);

                        DialogResult result = MessageBox.Show(
                                $"TOTAL: {Total:C} finalizado",
                                "Mensake",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );
                    }
                    else
                    {
                        MessageBox.Show("✅ La venta fue guardada localmente. " +
                                 "Será sincronizada con AFIP cuando vuelva la conexión al servidor central.",
                                 "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else if (_tipo == "ND")
                {
                    NotaDebito nd = (NotaDebito)_operacion;
                    decimal PrecioOriginalND = _operacion.Importe;

                    var configafip = bllAfip.GetDatos();
                    
                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;

                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if(metodo == "Débito")
                        {
                            tarjeta = true;
                        }
                        if (metodo == "Débito")
                            tarjeta = true;

                        if (metodo == "Crédito")
                        {
                            tarjeta = true;
                        }
                    }

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;

                    NDId = ndBll.InsertNotaDebito(nd, _detalle);
        
                    if (NDId > 0) {
                        if (configafip != null && configafip.EnviaAfip)
                        {
                            try
                            {

                                var result = FacturaAfipA(NDId);

                                if (result == "Valido")
                                {
                                    // Preguntar si desea enviar el PDF automáticamente
                                    DialogResult resultado = MessageBox.Show(
                                        "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                        "Envío de PDF",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question
                                    );

                                    bool enviarPDF = resultado == DialogResult.Yes;
                                    ndBll.CofirmarND(nd,NDId,enviarPDF);

                                    //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                    //FacturaTicket factura = TicketBLL.ObtenerND(NCId);

                                    //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                    foreach (DataGridViewRow row in dgvPagos.Rows)
                                    {
                                        decimal totalPendiente = Total;

                                        string metodo = row.Cells["FormaPago"].Value.ToString();
                                        decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                        // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                        decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                        fp = new FormaPago
                                        {
                                            Operacion_ID = NDId,
                                            Metodo = metodo,
                                            Cupon = row.Cells["Cupon"].Value.ToString(),
                                            MontoIngresado = montoARegistrar,
                                            MontoVenta = PrecioOriginalND
                                        };

                                        if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                        {
                                            fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                            fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                        }

                                        string tipo;
                                        if (_tipo == "NC")
                                        {
                                            tipo = "NOTA CREDITO";
                                        }
                                        else if (_tipo == "ND")
                                        {
                                            tipo = "ND_CLIENTE";
                                        }
                                        else
                                        {
                                            tipo = "VENTA";
                                        }

                                        fp.Vuelto = 0;

                                        ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                        totalPendiente -= montoARegistrar;
                                        if (totalPendiente <= 0)
                                            break;
                                    }

                                    //printer.Imprimir();

                                }
                                else
                                {
                                    MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                       "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }

                            }
                            catch (Exception exAfip)
                            {
                                MessageBox.Show("Error al facturar en AFIP: " + exAfip.Message,
                                                "AFIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            // Preguntar si desea enviar el PDF automáticamente
                            DialogResult resultado = MessageBox.Show(
                                "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                "Envío de PDF",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            bool enviarPDF = resultado == DialogResult.Yes;

                            ndBll.CofirmarND(nd,NDId,enviarPDF);

                            //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                            //FacturaTicket factura = TicketBLL.ObtenerND(NCId);

                            //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                            foreach (DataGridViewRow row in dgvPagos.Rows)
                            {
                                decimal totalPendiente = Total;

                                string metodo = row.Cells["FormaPago"].Value.ToString();
                                decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                fp = new FormaPago
                                {
                                    Operacion_ID = NDId,
                                    Metodo = metodo,
                                    Cupon = row.Cells["Cupon"].Value.ToString(),
                                    MontoIngresado = montoARegistrar,
                                    MontoVenta = PrecioOriginalND
                                };

                                if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                {
                                    fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                    fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                }

                                string tipo;
                                if (_tipo == "NC")
                                {
                                    tipo = "NOTA CREDITO";
                                }
                                else if (_tipo == "ND")
                                {
                                    tipo = "ND_CLIENTE";
                                }
                                else
                                {
                                    tipo = "VENTA";
                                }

                                fp.Vuelto = 0;

                                ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                totalPendiente -= montoARegistrar;
                                if (totalPendiente <= 0)
                                    break;
                            }

                            //printer.Imprimir();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error al gemerar la ND",
                             "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else if (_tipo == "NC")
                {
                    var configafip = bllAfip.GetDatos();

                    NotaCredito nc = (NotaCredito)_operacion;
                    decimal PrecioOriginalNC = _operacion.Importe;

                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;

                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if (metodo == "Débito")
                            tarjeta = true;

                        if (metodo == "Crédito")
                        {
                            tarjeta = true;
                        }
                    }

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;

                    NCId = ncbll.InsertNotaCredito(nc, _detalle);
                    if (NCId > 0)
                    {
                        if (configafip != null && configafip.EnviaAfip)
                        {
                            try
                            {
                                var result = FacturaAfipA(NCId);

                                if (result == "Valido")
                                {
                                    // Preguntar si desea enviar el PDF automáticamente
                                    DialogResult resultado = MessageBox.Show(
                                        "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                        "Envío de PDF",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question
                                    );

                                    bool enviarPDF = resultado == DialogResult.Yes;

                                    //ncbll.ConfirmarNC(nc,NCId, nc.Deposito,enviarPDF);

                                    //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                    //FacturaTicket factura = TicketBLL.ObtenerNC(NCId);

                                    //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                    foreach (DataGridViewRow row in dgvPagos.Rows)
                                    {
                                        decimal totalPendiente = Total;

                                        string metodo = row.Cells["FormaPago"].Value.ToString();
                                        decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                        // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                        decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                        FormaPago fp = new FormaPago
                                        {
                                            Operacion_ID = NCId,
                                            Metodo = metodo,
                                            MontoIngresado = montoARegistrar,
                                            Cupon = row.Cells["Cupon"].Value.ToString(),
                                            MontoVenta = PrecioOriginalNC
                                        };

                                        if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                        {
                                            fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                            fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                        }

                                        string tipo;
                                        if (_tipo == "NC")
                                        {
                                            tipo = "NOTA CREDITO";
                                        }
                                        else
                                        {
                                            tipo = "VENTA";
                                        }
                                        fp.Vuelto = 0;

                                        ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                        totalPendiente -= montoARegistrar;
                                        if (totalPendiente <= 0)
                                            break;
                                    }

                                    //printer.Imprimir();

                                }
                                else
                                {

                                    MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                         "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            catch (Exception exAfip)
                            {
                                MessageBox.Show("Error al facturar en AFIP: " + exAfip.Message,
                                                "AFIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                        else
                        {
                            // Preguntar si desea enviar el PDF automáticamente
                            DialogResult resultado = MessageBox.Show(
                                "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                "Envío de PDF",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            bool enviarPDF = resultado == DialogResult.Yes;

                            ncbll.ConfirmarNC(nc,NCId, nc.Deposito);

                            //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                            //FacturaTicket factura = TicketBLL.ObtenerNC(NCId);

                            //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                            foreach (DataGridViewRow row in dgvPagos.Rows)
                            {
                                decimal totalPendiente = Total;

                                string metodo = row.Cells["FormaPago"].Value.ToString();
                                decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                FormaPago fp = new FormaPago
                                {
                                    Operacion_ID = NCId,
                                    Metodo = metodo,
                                    MontoIngresado = montoARegistrar,
                                    Cupon = row.Cells["Cupon"].Value.ToString(),
                                    MontoVenta = PrecioOriginalNC
                                };

                                if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                {
                                    fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                    fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                }

                                string tipo;
                                if (_tipo == "NC")
                                {
                                    tipo = "NOTA CREDITO";
                                }
                                else
                                {
                                    tipo = "VENTA";
                                }
                                fp.Vuelto = 0;

                                ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                totalPendiente -= montoARegistrar;
                                if (totalPendiente <= 0)
                                    break;
                            }

                            //printer.Imprimir();
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error Al generar la NC",
                                 "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else if (_tipo == "PENDIENTE")
                {
                    Venta vt = (Venta)_operacion;
                    decimal PrecioOriginal = _operacion.Importe;

                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;

                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if (metodo == "Débito")
                            tarjeta = true;

                        if (metodo == "Crédito")
                        {
                            tarjeta = true;
                            _operacion.Importe = totalFinal;
                            // ✅ Recalcular IVA y neto basados en _detalle
                            if (_detalle != null && _detalle.Rows.Count > 0)
                            {
                                decimal totalIvaPorcentaje = 0m;
                                decimal totalBruto = 0m;

                                foreach (DataRow det in _detalle.Rows)
                                {
                                    decimal ivaPorcentaje = Convert.ToDecimal(det["IvaPorcentaje"]);
                                    decimal totalLinea = Convert.ToDecimal(det["Total"]);

                                    totalIvaPorcentaje += ivaPorcentaje;
                                    totalBruto += totalLinea;
                                }

                                // Promedio ponderado del IVA si hay diferentes tipos
                                decimal ivaPromedio = totalIvaPorcentaje / _detalle.Rows.Count;

                                // ✅ Recalcular neto en función del totalFinal
                                decimal nuevoNeto = totalFinal / (1 + (ivaPromedio / 100m));
                                decimal nuevoIvaMonto = totalFinal - nuevoNeto;

                                // (opcional) Actualizar DetalleVenta si querés reflejarlo en cada línea
                                foreach (DataRow det in _detalle.Rows)
                                {
                                    decimal ivaLinea = Convert.ToDecimal(det["IvaPorcentaje"]);
                                    decimal proporcion = Convert.ToDecimal(det["Total"]) / totalBruto;

                                    // distribuir proporcionalmente
                                    decimal totalLineaNuevo = totalFinal * proporcion;
                                    decimal netoLineaNuevo = totalLineaNuevo / (1 + (ivaLinea / 100m));

                                    det["Total"] = totalLineaNuevo;
                                    det["Neto"] = netoLineaNuevo;
                                }

                                _operacion.MontoIva = nuevoIvaMonto;
                            }

                        }
                    }

                    _operacion.Importe = totalFinal;

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;

                    try
                    {
                        var result = FacturaAfipA(vt.Venta_ID);

                        if (result == "Valido")
                        {
                            // Preguntar si desea enviar el PDF automáticamente
                            DialogResult resultado = MessageBox.Show(
                                "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                "Envío de PDF",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            bool enviarPDF = resultado == DialogResult.Yes;
                            ventaBLL.ConfirmarVenta(vt, vt.Venta_ID, vt.CodCliente, enviarPDF);

                            FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                            FacturaTicket factura = TicketBLL.ObtenerFactura(vt.Venta_ID);

                            FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                            string tipo;
                            if (_tipo == "NC")
                            {
                                tipo = "NOTA CREDITO";
                            }
                            else
                            {
                                tipo = "VENTA";
                            }

                            decimal vuelto = pagadoEfectivo - Total;
                            if (vuelto < 0) vuelto = 0; // nunca mostrar negativo

                            foreach (DataGridViewRow row in dgvPagos.Rows)
                            {
                                decimal totalPendiente = Total;

                                string metodo = row.Cells["FormaPago"].Value.ToString();
                                decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                fp = new FormaPago
                                {
                                    Operacion_ID = VentaID,
                                    Metodo = metodo,
                                    MontoIngresado = montoARegistrar,
                                    Cupon = row.Cells["Cupon"].Value.ToString(),
                                    MontoVenta = PrecioOriginal
                                };

                                if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                {
                                    fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                    fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                }

                                fp.Vuelto = vuelto;
                                ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                totalPendiente -= montoARegistrar;
                                if (totalPendiente <= 0)
                                    break;
                            }
                            printer.Imprimir();

                        }
                        else
                        {
                            MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                    }
                    catch (Exception exAfip)
                    {
                        MessageBox.Show("Error al facturar en AFIP: " + exAfip.Message,
                                        "AFIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    var configafip = bllAfip.GetDatos();

                    Venta vt = (Venta)_operacion;
                    decimal PrecioOriginal = _operacion.Importe;
                    decimal totalAbonado = 0;
                    foreach (DataGridViewRow row in dgvPagos.Rows)
                    {
                        decimal monto = Convert.ToDecimal(row.Cells["Monto"].Value);
                        totalFinal += monto;
                        totalAbonado += monto;
                        string metodo = row.Cells["FormaPago"].Value.ToString();

                        if (metodo == "Efectivo")
                            pagadoEfectivo += monto;

                        if (metodo == "Transferencia" || metodo == "QR")
                            tieneTransferencia = true;

                        if(metodo == "Débito")
                            tarjeta = true;
                        if(metodo == "QR" || metodo == "POS / POSNET")
                        {
                            qrpost = true;
                        }
                        if(metodo == "Crédito")
                        {
                            tarjeta = true;
                            _operacion.Importe = totalFinal;
                            // ✅ Recalcular IVA y neto basados en _detalle
                            if (_detalle != null && _detalle.Rows.Count > 0)
                            {
                                decimal totalIvaPorcentaje = 0m;
                                decimal totalBruto = 0m;

                                foreach (DataRow det in _detalle.Rows)
                                {
                                    decimal ivaPorcentaje = Convert.ToDecimal(det["IvaPorcentaje"]);
                                    decimal totalLinea = Convert.ToDecimal(det["Total"]);

                                    totalIvaPorcentaje += ivaPorcentaje;
                                    totalBruto += totalLinea;
                                }

                                // Promedio ponderado del IVA si hay diferentes tipos
                                decimal ivaPromedio = totalIvaPorcentaje / _detalle.Rows.Count;

                                // ✅ Recalcular neto en función del totalFinal
                                decimal nuevoNeto = totalFinal / (1 + (ivaPromedio / 100m));
                                decimal nuevoIvaMonto = totalFinal - nuevoNeto;

                                // (opcional) Actualizar DetalleVenta si querés reflejarlo en cada línea
                                foreach (DataRow det in _detalle.Rows)
                                {
                                    decimal ivaLinea = Convert.ToDecimal(det["IvaPorcentaje"]);
                                    decimal proporcion = Convert.ToDecimal(det["Total"]) / totalBruto;

                                    // distribuir proporcionalmente
                                    decimal totalLineaNuevo = totalFinal * proporcion;
                                    decimal netoLineaNuevo = totalLineaNuevo / (1 + (ivaLinea / 100m));

                                    det["Total"] = totalLineaNuevo;
                                    det["Neto"] = netoLineaNuevo;
                                }

                                _operacion.MontoIva = nuevoIvaMonto;
                            }

                        }
                    }

                    int userid = SessionManager.CajaAcutalID;

                    string codcliente = _operacion.CodigoCliente;


                    VentaID = ventaBLL.InsertarVenta(vt, _detalle, userid);

                    if (VentaID > 0)
                    { 

                        if (_tipo == "FCA")
                        {
                            if (configafip != null && configafip.EnviaAfip)
                            {
                                try
                                {
                                    EstadoSistema estado = new EstadoSistema();

                                    if (estado.AfipOnline())
                                    {
                                        var result = FacturaAfipA(VentaID);

                                        if (result == "Valido")
                                        {
                                            // Preguntar si desea enviar el PDF automáticamente
                                            DialogResult resultado = MessageBox.Show(
                                                "¿Desea enviar el PDF por WhatsApp ?",
                                                "Envío de PDF",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question
                                            );

                                            bool enviarPDF = resultado == DialogResult.Yes;
                                            ventaBLL.ConfirmarVenta(vt, VentaID, vt.CodCliente, enviarPDF);

                                            string tipo;
                                            if (_tipo == "NC")
                                            {
                                                tipo = "NOTA CREDITO";
                                            }
                                            else
                                            {
                                                tipo = "VENTA";
                                            }

                                            decimal vuelto = pagadoEfectivo - Total;
                                            if (vuelto < 0) vuelto = 0; // nunca mostrar negativo

                                            foreach (DataGridViewRow row in dgvPagos.Rows)
                                            {
                                                decimal totalPendiente = Total;

                                                string metodo = row.Cells["FormaPago"].Value.ToString();
                                                decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                                // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                                decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                                fp = new FormaPago
                                                {
                                                    Operacion_ID = VentaID,
                                                    Metodo = metodo,
                                                    MontoIngresado = montoARegistrar,
                                                    Cupon = row.Cells["Cupon"].Value.ToString(),
                                                    MontoVenta = PrecioOriginal
                                                };

                                                if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                                {
                                                    fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                                    fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                                }

                                                fp.Vuelto = vuelto;

                                                ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                                totalPendiente -= montoARegistrar;
                                                if (totalPendiente <= 0)
                                                    break;
                                            }


                                            FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                            FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                                            FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                            printer.Imprimir();
                                        }
                                        else
                                        {
                                            MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        }
                                    }
                                    else
                                    {
                                        FacturaTicketBLL TicketBLL = new FacturaTicketBLL();
                                        FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                                        FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);
                                        printer.ImprimirConCodigoDeBarras();
                                    }

                                }
                                catch (Exception exAfip)
                                {
                                    MessageBox.Show("Error al facturar en AFIP: " + exAfip.Message,
                                                    "AFIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                // Preguntar si desea enviar el PDF automáticamente
                                DialogResult resultado = MessageBox.Show(
                                    "¿Desea enviar el PDF por WhatsApp?",
                                    "Envío de PDF",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                );

                                bool enviarPDF = resultado == DialogResult.Yes;
                                ventaBLL.ConfirmarVenta(vt, VentaID, vt.CodCliente, enviarPDF);

                                string tipo;
                                if (_tipo == "NC")
                                {
                                    tipo = "NOTA CREDITO";
                                }
                                else
                                {
                                    tipo = "VENTA";
                                }

                                decimal vuelto = pagadoEfectivo - Total;
                                if (vuelto < 0) vuelto = 0; // nunca mostrar negativo

                                foreach (DataGridViewRow row in dgvPagos.Rows)
                                {
                                    decimal totalPendiente = Total;

                                    string metodo = row.Cells["FormaPago"].Value.ToString();
                                    decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                    // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                    decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                    fp = new FormaPago
                                    {
                                        Operacion_ID = VentaID,
                                        Metodo = metodo,
                                        MontoIngresado = montoARegistrar,
                                        Cupon = row.Cells["Cupon"].Value.ToString(),
                                        MontoVenta = PrecioOriginal
                                    };

                                    if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                    {
                                        fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                        fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                    }

                                    fp.Vuelto = vuelto;

                                    ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                    totalPendiente -= montoARegistrar;
                                    if (totalPendiente <= 0)
                                        break;
                                }


                                //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                //FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                                //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                //printer.Imprimir();
                            }
                        }
                        else
                        {

                            if (pagadoEfectivo > 0)
                            {
                                decimal vuelto = pagadoEfectivo - Total;
                                if (vuelto < 0) vuelto = 0; // nunca mostrar negativo

                                string tipo;
                                if (_tipo == "NC")
                                {
                                    tipo = "NOTA CREDITO";
                                }
                                else
                                {
                                    tipo = "VENTA";
                                }


                                foreach (DataGridViewRow row in dgvPagos.Rows)
                                {
                                    decimal totalPendiente = Total;

                                    string metodo = row.Cells["FormaPago"].Value.ToString();
                                    decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);

                                    // ✅ CORRECCIÓN: nunca registrar más del total pendiente
                                    decimal montoARegistrar = Math.Min(montoIngresado, totalPendiente);

                                    fp = new FormaPago
                                    {
                                        Operacion_ID = VentaID,
                                        Metodo = metodo,
                                        MontoIngresado = montoARegistrar,
                                        Cupon = row.Cells["Cupon"].Value.ToString(),
                                        MontoVenta = PrecioOriginal
                                    };

                                    if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                    {
                                        fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                        fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                    }

                                    fp.Vuelto = vuelto;

                                    ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);

                                    totalPendiente -= montoARegistrar;
                                    if (totalPendiente <= 0)
                                        break;

                                }

                                DialogResult result = MessageBox.Show(
                                    $"TOTAL: {Total:C}\nTotal abonado {totalAbonado:C}\nVuelto: {vuelto:C}\n\n¿Desea imprimir el ticket?",
                                    "Resumen de Pago en Efectivo",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                );

                                byte[] abrirCajon = new byte[] { 27, 112, 0, 60, 120 };
                                RawPrinterHelper.SendBytesToPrinter("POS80 Printer", abrirCajon);

                                // Preguntar si desea enviar el PDF automáticamente
                                DialogResult resultado = MessageBox.Show(
                                    "¿Desea enviar el PDF por WhatsApp?",
                                    "Envío de PDF",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                );

                                bool enviarPDF = resultado == DialogResult.Yes;
                                ventaBLL.ConfirmarVenta(vt, VentaID, vt.CodCliente, enviarPDF);

                                if (result == DialogResult.Yes)
                                {
                                    ImprimirTicket(VentaID, Total, pagadoEfectivo, vuelto);
                                    ventaBLL.UpdateEstado("TICKETEADO", VentaID);
                                }
                                else
                                {
                                    ventaBLL.UpdateEstado("TICKETEADO", VentaID);
                                }

                                _ultimaVentaID = VentaID;
                                _ultimoTotal = Total;
                                _ultimoPagadoEfectivo = pagadoEfectivo;
                                _ultimoVuelto = vuelto;
                            }
                            else if (tieneTransferencia || tarjeta || qrpost)
                            {
                                //frm_ConfirmarPago frm = new frm_ConfirmarPago("Transferencia/Tarjeta/QR", Total);

                                //var dialog = frm.ShowDialog();

                                //if (!frm.PagoConfirmado || dialog != DialogResult.OK)
                                //{
                                //    MessageBox.Show("La operación fue cancelada. No se enviará a AFIP.");
                                //    return; // ❌ CORTA TODO
                                //}

                                    try
                                    {
                                        if (configafip != null && configafip.EnviaAfip)
                                        {
                                            var result = FacturaAfipB();

                                            if (result == "Valido")
                                            {
                                                // Preguntar si desea enviar el PDF automáticamente
                                                DialogResult resultado = MessageBox.Show(
                                                    "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                                    "Envío de PDF",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question
                                                );

                                                bool enviarPDF = resultado == DialogResult.Yes;
                                                ventaBLL.ConfirmarVenta(vt, VentaID, vt.CodCliente, enviarPDF);

                                            string tipo;
                                            if (_tipo == "NC")
                                            {
                                                tipo = "NOTA CREDITO";
                                            }
                                            else
                                            {
                                                tipo = "VENTA";
                                            }

                                            foreach (DataGridViewRow row in dgvPagos.Rows)
                                            {

                                                decimal totalPendiente = Total;

                                                string metodo = row.Cells["FormaPago"].Value.ToString();
                                                decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);
                                                decimal montoARegistrar = 0;
                                                if (metodo == "Crédito")
                                                {
                                                    montoARegistrar = montoIngresado;
                                                }
                                                else
                                                {
                                                    montoARegistrar = Math.Min(montoIngresado, totalPendiente);
                                                }



                                                fp = new FormaPago
                                                {
                                                    Operacion_ID = VentaID,
                                                    Metodo = metodo,
                                                    MontoIngresado = montoARegistrar,
                                                    Cupon = row.Cells["Cupon"].Value.ToString(),
                                                    MontoVenta = PrecioOriginal
                                                };

                                                if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                                {
                                                    fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                                    fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                                }

                                                fp.Vuelto = 0;

                                                ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);
                                                totalPendiente -= montoARegistrar;
                                                if (totalPendiente <= 0)
                                                    break;
                                            }

                                            //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                            //FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                                            //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                            //printer.Imprimir();

                                        }
                                        else
                                        {
                                            MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        }
                                    }
                                    else
                                    {
                                        // Preguntar si desea enviar el PDF automáticamente
                                        DialogResult resultado = MessageBox.Show(
                                            "¿Desea enviar el PDF por WhatsApp automáticamente?",
                                            "Envío de PDF",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question
                                        );

                                        bool enviarPDF = resultado == DialogResult.Yes;
                                        ventaBLL.ConfirmarVenta(vt, VentaID, vt.CodCliente, enviarPDF);

                                        string tipo;
                                        if (_tipo == "NC")
                                        {
                                            tipo = "NOTA CREDITO";
                                        }
                                        else
                                        {
                                            tipo = "VENTA";
                                        }

                                        foreach (DataGridViewRow row in dgvPagos.Rows)
                                        {

                                            decimal totalPendiente = Total;

                                            string metodo = row.Cells["FormaPago"].Value.ToString();
                                            decimal montoIngresado = Convert.ToDecimal(row.Cells["Monto"].Value);
                                            decimal montoARegistrar = 0;
                                            if (metodo == "Crédito")
                                            {
                                                montoARegistrar = montoIngresado;
                                            }
                                            else
                                            {
                                                montoARegistrar = Math.Min(montoIngresado, totalPendiente);
                                            }



                                            fp = new FormaPago
                                            {
                                                Operacion_ID = VentaID,
                                                Metodo = metodo,
                                                MontoIngresado = montoARegistrar,
                                                Cupon = row.Cells["Cupon"].Value.ToString(),
                                                MontoVenta = PrecioOriginal
                                            };

                                            if (fp.Metodo == "Crédito" && row.Cells["CantidadCuotas"].Value.ToString() != "-")
                                            {
                                                fp.Cuotas = int.Parse(row.Cells["CantidadCuotas"].Value.ToString());
                                                fp.ValorCuota = decimal.Parse(row.Cells["ValorCuota"].Value.ToString());
                                            }

                                            fp.Vuelto = 0;

                                            ventaBLL.InsertarFormaPago(fp, tipo, SessionManager.CajaAcutalID);
                                            totalPendiente -= montoARegistrar;
                                            if (totalPendiente <= 0)
                                                break;
                                        }

                                        //FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                                        //FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                                        //FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                                        //printer.Imprimir();
                                    }
                                }   
                                catch (Exception exAfip)
                                {
                                    MessageBox.Show("Error al facturar en AFIP: " + exAfip.Message,
                                                    "AFIP", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }

                    }
                }
                 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar presupuesto: " + ex.Message,
                                      "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region PDF
        private void ImprimirTicket(int ventaid, decimal total, decimal pagado, decimal vuelto)
        {
            PrintDocument printDoc = new PrintDocument();

            string impresoraPrincipal = "POS80 Printer";
            string impresoraFallback = "Microsoft Print to PDF";

            var impresoras = PrinterSettings.InstalledPrinters;

            // Si existe POS80, usarla
            if (impresoras.Cast<string>().Any(p => p.Equals(impresoraPrincipal, StringComparison.OrdinalIgnoreCase)))
            {
                printDoc.PrinterSettings.PrinterName = impresoraPrincipal;
            }
            else
            {
                // Si NO está POS80, usar Microsoft PDF
                printDoc.PrinterSettings.PrinterName = impresoraFallback;
            }


            // Ticket de 80 mm (300px) de ancho y alto 1000px
            PaperSize ticket = new PaperSize("Ticket", 300, 1000);
            printDoc.DefaultPageSettings.PaperSize = ticket;

            DataTable detalla = ventaBLL.GetProdPrint(ventaid);

            printDoc.PrintPage += (sender, e) =>
            {
                System.Drawing.Font fuenteTitulo = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                System.Drawing.Font fuenteNormal = new System.Drawing.Font("Arial", 7, FontStyle.Regular);
                System.Drawing.Font fuenteBold = new System.Drawing.Font("Arial", 7, FontStyle.Bold);
                System.Drawing.Font fuenteItalica = new System.Drawing.Font("Arial", 7, FontStyle.Italic);

                float y = 10;
                int ancho = ticket.Width;

                // ---------- CABECERA ----------
                string titulo = "PK";
                e.Graphics.DrawString(titulo, fuenteTitulo, Brushes.Black,
                    (ancho - e.Graphics.MeasureString(titulo, fuenteTitulo).Width) / 2, y);
                y += 30;

                string fecha = "Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                e.Graphics.DrawString(fecha, fuenteNormal, Brushes.Black,
                    (ancho - e.Graphics.MeasureString(fecha, fuenteNormal).Width) / 2, y);
                y += 25;

                e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
                y += 15;

                // ---------- ENCABEZADO DETALLE ----------
                int colProd = 1;    // columna producto
                int colCant = 110;  // columna cantidad
                int colUnit = 155;  // columna precio unitario
                int colSubt = 250;  // columna subtotal
                int colDesc = 200;  // columna descuento (ajustada)

                e.Graphics.DrawString("Producto", fuenteBold, Brushes.Black, colProd, y);
                e.Graphics.DrawString("Cant", fuenteBold, Brushes.Black, colCant, y);
                e.Graphics.DrawString("P.U", fuenteBold, Brushes.Black, colUnit, y);
                e.Graphics.DrawString("Desc.", fuenteBold, Brushes.Black, colDesc, y);
                e.Graphics.DrawString("Sub", fuenteBold, Brushes.Black, colSubt, y);

                y += 25;

                // ---------- DETALLE PRODUCTOS ----------
                foreach (DataRow row in detalla.Rows)
                {
                    string producto = row["Nombre"].ToString();
                    int cantidad = Convert.ToInt32(row["Cantidad"]);
                    decimal precioUnit = Convert.ToDecimal(row["PrecioUnitario"]);
                    decimal subtotal = cantidad * precioUnit;
                    decimal Deceutno = Convert.ToDecimal(row["Descuento"]);

                    decimal precioUnitSinDesc = precioUnit / (1 - (Deceutno / 100m));
                    decimal montoDescuento = precioUnitSinDesc - precioUnit;
                    // 🔹 Imprimir nombre con salto de línea automático
                    int anchoProd = 110; // ancho reservado para el producto
                    float usadoY = DrawStringMultiline(e.Graphics, producto, fuenteNormal, Brushes.Black, colProd, y, anchoProd);

                    // 🔹 Cantidad, Precio y Subtotal → en la primera línea del producto
                    e.Graphics.DrawString(cantidad.ToString(), fuenteNormal, Brushes.Black, colCant, y);
                    e.Graphics.DrawString(precioUnitSinDesc.ToString("0.00"), fuenteNormal, Brushes.Black, colUnit, y);
                    e.Graphics.DrawString(montoDescuento.ToString("0.00"), fuenteNormal, Brushes.Black, colDesc, y);
                    e.Graphics.DrawString(subtotal.ToString("0.00"), fuenteNormal, Brushes.Black, colSubt, y);


                    y += usadoY + 5;
                }

                e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
                y += 20;

                DataTable pagos = ventaBLL.GetFPTicket(ventaid);

                e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
                y += 20;
                // ---------- TOTALES ----------
                int colLabel = 10;      // columna de texto
                int colImporte = 230;

                // ---------- DESCUENTO GENERAL ----------
                decimal descVal = pagos.AsEnumerable().Sum(r => r.Field<decimal>("DescuentoGeneralPorc")); // 👈 Sin "Porc"
                                                                                                           // O prueba con:
                if (descVal > 0) // 👈 Solo mostrar si hay descuento
                {
                    decimal totalOriginal = total / (1 - (descVal / 100m));

                    // 🔹 El descuento es la diferencia
                    decimal montoDescuento = totalOriginal - total;

                    string descTxt = "DESCUENTO:";
                    string totalDesc = montoDescuento.ToString("C");
                    e.Graphics.DrawString(descTxt, fuenteBold, Brushes.Black, colLabel, y);
                    e.Graphics.DrawString(totalDesc, fuenteBold, Brushes.Black,
                        colImporte - (int)e.Graphics.MeasureString(totalDesc, fuenteBold).Width, y);
                    y += 25;
                }

                // columna donde terminan los importes

                string totalTxt = "TOTAL:";
                string totalVal = total.ToString("C");
                e.Graphics.DrawString(totalTxt, fuenteBold, Brushes.Black, colLabel, y);
                e.Graphics.DrawString(totalVal, fuenteBold, Brushes.Black,
                    colImporte - (int)e.Graphics.MeasureString(totalVal, fuenteBold).Width, y);
                y += 25;


                e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
                y += 15;

                string pagosTxt = "FORMAS DE PAGO:";
                e.Graphics.DrawString(pagosTxt, fuenteBold, Brushes.Black, colLabel, y);
                y += 20;
                // 🔹 Imprimir cada método de pago usado
                foreach (DataRow pago in pagos.Rows)
                {
                    string metodo = pago["FormaPago"].ToString();
                    decimal monto = Convert.ToDecimal(pago["MontoIngresado"]);

                    string lineaPago = $"{metodo}:";
                    string montoPago = monto.ToString("C");

                    e.Graphics.DrawString(lineaPago, fuenteNormal, Brushes.Black, colLabel, y);
                    e.Graphics.DrawString(montoPago, fuenteNormal, Brushes.Black,
                        colImporte - (int)e.Graphics.MeasureString(montoPago, fuenteNormal).Width, y);
                    y += 20;
                }


                decimal totalPagos = pagos.AsEnumerable().Sum(r => r.Field<decimal>("MontoIngresado"));
                string totalAbonadoTxt = "TOTAL ABONADO:";
                string totalAbonadoVal = totalPagos.ToString("C");
                e.Graphics.DrawString(totalAbonadoTxt, fuenteBold, Brushes.Black, colLabel, y);
                e.Graphics.DrawString(totalAbonadoVal, fuenteBold, Brushes.Black,
                    colImporte - (int)e.Graphics.MeasureString(totalAbonadoVal, fuenteBold).Width, y);
                y += 25;

                string vueltoTxt = "VUELTO:";
                string vueltoVal = vuelto.ToString("C");
                e.Graphics.DrawString(vueltoTxt, fuenteNormal, Brushes.Black, colLabel, y);
                e.Graphics.DrawString(vueltoVal, fuenteNormal, Brushes.Black,
                    colImporte - (int)e.Graphics.MeasureString(vueltoVal, fuenteNormal).Width, y);
                y += 40;

                // ---------- PIE ----------
                string gracias = "¡Gracias por su compra!";
                e.Graphics.DrawString(gracias, fuenteItalica, Brushes.Black,
                    (ancho - e.Graphics.MeasureString(gracias, fuenteItalica).Width) / 2, y);
            };

            printDoc.EndPrint += (s, e) =>
            {
                // ESC p m t1 t2
                byte[] abrirCajon = new byte[] { 27, 112, 0, 60, 120 };
                RawPrinterHelper.SendBytesToPrinter(printDoc.PrinterSettings.PrinterName, abrirCajon);
            };

            printDoc.Print();
        }

        /// <summary>
        /// Imprime texto con salto de línea automático si supera el ancho.
        /// Devuelve el alto usado.
        /// </summary>
        private float DrawStringMultiline(Graphics g, string text, System.Drawing.Font font, Brush brush, float x, float y, int maxWidth)
        {
            string[] palabras = text.Split(' ');
            string linea = "";
            float startY = y;

            foreach (string p in palabras)
            {
                string temp = (linea.Length == 0 ? "" : linea + " ") + p;
                SizeF size = g.MeasureString(temp, font);

                if (size.Width > maxWidth)
                {
                    g.DrawString(linea, font, brush, x, y);
                    y += font.GetHeight() + 2;
                    linea = p;
                }
                else
                {
                    linea = temp;
                }
            }

            if (!string.IsNullOrEmpty(linea))
            {
                g.DrawString(linea, font, brush, x, y);
                y += font.GetHeight() + 2;
            }

            return y - startY;
        }
        #endregion

        #region Facturacion

        private int GetAfipIvaId(decimal porcentaje)
        {
            switch (porcentaje)
            {
                case 21: return 5;
                case 10.5m: return 4;
                case 27: return 6;
                case 5: return 8;
                case 2.5m: return 9;
                case 0: return 3; // exento
                default: return 5; // fallback: 21%
            }
        }


        public string FacturaAfipA(int _operacionID)
        {
            if (_tipo == "NC")
            {
                NotaCredito ns = (NotaCredito)_operacion;
            }
            else if (_tipo == "ND")
            {
                NotaDebito nd = (NotaDebito)_operacion;
            }
            else
            {
                Venta ps = (Venta)_operacion;
            }


            AfipConfig.ServiceId = "wsfe";

            var afip = new AfipService();
            var ticket = afip.Autenticar("wsfe");

            var wsfe = new AfipWsFeService();

            DataTable empresa = ventaBLL.GetEmpresa();

            int situivaEmpresa = 0;

            foreach (DataRow em in empresa.Rows)
            {
                situivaEmpresa = Convert.ToInt32(em["CondicionIva"].ToString());
            }

            DataTable cliente;
            if (_tipo == "NC")
            {
                cliente = ncbll.GetClienteNC(_operacionID);
            } else if (_tipo == "ND")
            {
                cliente = ndBll.GetClienteND(_operacionID);
            }
            else
            {
                cliente = ventaBLL.GetClienteFac(_operacionID);
            }

            int tipoComprobante = 0;
            string letra = "";
            string Dni = "";
            string CUIT = "";
            int TipoDoc = 0;
            int ivasitu = 0;

            foreach (DataRow cl in cliente.Rows)
            {
                Dni = cl["DNI"].ToString();
                CUIT = cl["CUIT"].ToString();
                TipoDoc = Convert.ToInt32(cl["TipoDocumentoAfip"].ToString());
                ivasitu = Convert.ToInt32(cl["IvaSituacion"].ToString());
            }

            string fechaAsoc = "";
            int CbteTipoAsoc = 0;
            int NroAsoc = 0;


            if (_tipo == "NC" || _tipo == "ND")
            {

                foreach (DataRow dt in _detalle.Rows)
                {
                    if (dt["FacturaFecha"] != DBNull.Value)
                    {
                        DateTime fechaFactura = Convert.ToDateTime(dt["FacturaFecha"]);
                        fechaAsoc = fechaFactura.ToString("yyyyMMdd"); // formato AFIP
                    }

                    // 2. Tipo de comprobante asociado (ej: 1 = Factura A, 6 = Factura B, 11 = Factura C)
                    CbteTipoAsoc = Convert.ToInt32(dt["FacturaTipo"]);

                    // 3. Número de comprobante asociado
                    NroAsoc = Convert.ToInt32(dt["FacturaNro"]);
                }
            }

            int puntoVenta = 4;

            // Empresa inscripta
            if (situivaEmpresa == 1) // Empresa Inscripta
            {
                if (ivasitu == 1 || ivasitu == 2) // Cliente inscripto
                    letra = "A";
                else
                    letra = "B";
            }
            else // Empresa monotributista, exenta, CF
            {
                if (ivasitu == 1 || ivasitu == 2)
                {
                    letra = "C";
                }
                else
                {
                    letra = "B";
                }

            }

            // Después definís el comprobante según letra + tipo
            if (_tipo == "FCA")
            {
                if (letra == "A") tipoComprobante = 1;
                if (letra == "B") tipoComprobante = 6;
                if (letra == "C") tipoComprobante = 11;
            }
            else if (_tipo == "ND")
            {
                if (letra == "A") tipoComprobante = 2;
                if (letra == "B") tipoComprobante = 7;
                if (letra == "C") tipoComprobante = 12;
            }
            else if (_tipo == "NC")
            {
                if (letra == "A") tipoComprobante = 3;
                if (letra == "B") tipoComprobante = 8;
                if (letra == "C") tipoComprobante = 13;
            } else if (_tipo == "PENDIENTE")
            {
                if (letra == "A") tipoComprobante = 1;
                if (letra == "B") tipoComprobante = 6;
                if (letra == "C") tipoComprobante = 11;
            }

            if (_tipo == "FCA")   // FACTURA A
            {
                gruposIva = (
                    from r in _detalle.AsEnumerable()
                    group r by Convert.ToDecimal(r["IvaPorcentaje"]) into g
                    let subtotal1 = g.Sum(r => Convert.ToDecimal(r["Total"]))
                    let alicuota = g.Key
                    let baseImp = Math.Round(subtotal1 / (1 + (alicuota / 100m)), 2)
                    select new AfipFacturaRequest.AfipIvaDetalle
                    {
                        Id = GetAfipIvaId(alicuota),
                        BaseImp = baseImp,
                        Importe = Math.Round(subtotal1 - baseImp, 2)
                    }
                ).ToList();
            }
            else if (_tipo == "ND" || _tipo == "NC")
            {
                gruposIva = (
                    from r in _detalle.AsEnumerable()
                    group r by Convert.ToDecimal(r["IvaPorcentaje"]) into g
                    let importe = g.Sum(r => Convert.ToDecimal(r["ImporteAplicado"]))
                    let alicuota = g.Key
                    let baseImp = Math.Round(importe / (1 + (alicuota / 100m)), 2)
                    select new AfipFacturaRequest.AfipIvaDetalle
                    {
                        Id = GetAfipIvaId(alicuota),
                        BaseImp = baseImp,
                        Importe = Math.Round(importe - baseImp, 2)
                    }
                ).ToList();
            }
            else   // FACTURA B / C
            {
                gruposIva = (
                    from r in _detalle.AsEnumerable()
                    group r by Convert.ToDecimal(r["IvaPorcentaje"]) into g
                    let subtotal1 = g.Sum(r => Convert.ToDecimal(r["Total"]))
                    let alicuota = g.Key
                    let baseImp = Math.Round(subtotal1 / (1 + (alicuota / 100m)), 2)
                    select new AfipFacturaRequest.AfipIvaDetalle
                    {
                        Id = GetAfipIvaId(alicuota),
                        BaseImp = baseImp,
                        Importe = Math.Round(subtotal1 - baseImp, 2)
                    }
                ).ToList();
            }


            int ultimo = wsfe.ObtenerUltimoComprobante(ticket, puntoVenta, tipoComprobante);
            int siguiente = ultimo + 1;

            decimal Subtotal = gruposIva.Sum(x => x.BaseImp);
            decimal montoiva = gruposIva.Sum(x => x.Importe);
            decimal total = Subtotal + montoiva;

            _operacion.Importe = total;
            _operacion.MontoIva =   montoiva;

            if (tipoComprobante == 11 || tipoComprobante == 12 || tipoComprobante == 13)
            {
                total = _operacion.Importe;
                Subtotal = _operacion.Importe;
            }
            else
            {
                total = _operacion.Importe;
                Subtotal = Subtotal;
            }


            montoiva = _operacion.MontoIva;

            long docNumero = 0;
            if (TipoDoc == 99)
            {
                if(_operacion.Importe >= 1000000)
                {
                    docNumero = Convert.ToInt64(Dni);
                }
                else
                {
                    docNumero = 0;
                }
            }
            else if (TipoDoc == 96)
            {
                docNumero = Convert.ToInt64(Dni);
            }
            else if (TipoDoc == 80)
            {
                docNumero = Convert.ToInt64(CUIT);
            }


            int situiva = 0;
            if (ivasitu == 1)
            {
                situiva = 1;
            }
            else if (ivasitu == 2)
            {
                situiva = 6;
            }
            else if (ivasitu == 3)
            {
                situiva = 4;
            }
            else if (ivasitu == 4)
            {
                situiva = 5;
            }

            var factura = new AfipFacturaRequest
            {

                PuntoVenta = puntoVenta,
                TipoComprobante = tipoComprobante,
                NumeroComprobante = siguiente,

                DocTipo = TipoDoc,
                DocNro = docNumero,

                CbteAsocFecha = fechaAsoc,
                CbteAsocNro = NroAsoc,
                CbteAsocTipo = CbteTipoAsoc,

                ImporteTotal = total,
                ImporteNeto = Subtotal,
                ImporteIVA = montoiva,

                Fecha = DateTime.Now.ToString("yyyyMMdd"),
                Concepto = 1,
                Moneda = "PES",
                Cotizacion = 1,
                CondicionIVAReceptorId = situiva,
                CondicionIVAReceptorIdSpecified = "True",
                MonCotizSpecified = "True",

                Ivas = gruposIva
            };

            var resultado = wsfe.EnviarFactura(ticket, factura);

            MessageBox.Show($"NUMERO: {resultado.NumeroComprobante}\n" +
                $"CbtTipo: {resultado.CbteTipo}\n"+
                $"CAE: {resultado.CAE}\n" +
                $"Vto CAE: {resultado.VencimientoCAE}\n" +
                $"Resultado: {resultado.ResultadoDetalle}\n" +
                $"Observaciones: {resultado.Observaciones}\n" +
                $"Errores: {resultado.Errores}");

            string qrUrl = "";
            if (resultado.CAE != "")
            {
                qrUrl = wsfe.GenerarQrUrl(
                fecha: DateTime.Now.ToString("yyyy-MM-dd"),
                cuit: 20294621424,
                ptoVta: puntoVenta,
                tipoCmp: tipoComprobante,            // Factura B
                nroCmp: Convert.ToInt32(resultado.NumeroComprobante),
                importe: _operacion.Importe,
                moneda: "PES",
                ctz: 1,
                tipoDocRec: TipoDoc,        // CUIT
                nroDocRec: docNumero,
                tipoCodAut: "E",       // Electrónico
                codAut: Convert.ToInt64(resultado.CAE));
            }

            if (resultado.CAE == "")
            {
                return "error";
            }
            else
            {
                if(_tipo == "NC")
                {
                    ncbll.InsertCAE(_operacionID, resultado.CAE, resultado.VencimientoCAE, Convert.ToInt64(resultado.NumeroComprobante), qrUrl, resultado.PuntoVenta, resultado.CbteTipo);
                }else if(_tipo == "ND")
                {
                    ndBll.InsertCAE(_operacionID, resultado.CAE, resultado.VencimientoCAE, Convert.ToInt64(resultado.NumeroComprobante), qrUrl, resultado.PuntoVenta, resultado.CbteTipo);
                }
                else
                {
                    ventaBLL.InsertCAE(_operacionID, resultado.CAE, resultado.VencimientoCAE, Convert.ToInt64(resultado.NumeroComprobante), qrUrl, resultado.PuntoVenta, resultado.CbteTipo);
                }
        
                return "Valido";
            }

        }

        public string FacturaAfipB()
        {
            Venta ps = (Venta)_operacion;
            AfipConfig.ServiceId = "wsfe";

            var afip = new AfipService();
            var ticket = afip.Autenticar("wsfe");

            var wsfe = new AfipWsFeService();

            int puntoVenta = 4;
            int tipoComprobante = 6;

            var gruposIva = _detalle.AsEnumerable()
                .GroupBy(r => Convert.ToDecimal(r["IvaPorcentaje"]))
                .Select(g =>
                {
                    decimal alicuota = g.Key;
                    decimal subtotal = g.Sum(r => Convert.ToDecimal(r["Total"]));

                    decimal baseImp = Math.Round(subtotal / (1 + (alicuota / 100m)), 2);
                    decimal iva = Math.Round(subtotal - baseImp, 2);

                    return new AfipIvaDetalle
                    {
                        Id = GetAfipIvaId(alicuota),
                        BaseImp = baseImp,
                        Importe = iva
                    };
                })
                .ToList();


            decimal Subtotal = gruposIva.Sum(x => x.BaseImp);
            decimal montoiva = gruposIva.Sum(x => x.Importe);
            decimal total = Subtotal + montoiva;

            _operacion.Importe = total;
            _operacion.MontoIva = montoiva;

            int ultimo = wsfe.ObtenerUltimoComprobante(ticket, puntoVenta, tipoComprobante);
            int siguiente = ultimo + 1;

            decimal subtotal = Subtotal;
            var factura = new AfipFacturaRequest
            {

                PuntoVenta = puntoVenta,
                TipoComprobante = tipoComprobante,
                NumeroComprobante = siguiente,

                DocTipo = 99,
                DocNro = 0,

                ImporteTotal = _operacion.Importe,
                ImporteNeto = subtotal,
                Ivas = gruposIva,
                ImporteIVA = _operacion.MontoIva,

                Fecha = DateTime.Now.ToString("yyyyMMdd"),
                Concepto = 1,
                Moneda = "PES",
                Cotizacion = 1,
                CondicionIVAReceptorId = 5,
                CondicionIVAReceptorIdSpecified = "True",
                MonCotizSpecified = "True"
            };

            var resultado = wsfe.EnviarFactura(ticket, factura);

            MessageBox.Show($"NUMERO: {resultado.NumeroComprobante}\n " +
                $"CAE: {resultado.CAE}\n" +
                $"Vto CAE: {resultado.VencimientoCAE}\n" +
                $"Resultado: {resultado.ResultadoDetalle}\n" +
                $"Errores: {resultado.Errores}");

            string qrUrl = "";
            if (resultado.CAE != "")
            {
                qrUrl = wsfe.GenerarQrUrl(
                fecha: DateTime.Now.ToString("yyyy-MM-dd"),
                cuit: 20294621424,
                ptoVta: 1,
                tipoCmp: 6,            // Factura B
                nroCmp: Convert.ToInt32(resultado.NumeroComprobante),
                importe: _operacion.Importe,
                moneda: "PES",
                ctz: 1,
                tipoDocRec: 99,        // CUIT
                nroDocRec: 0,
                tipoCodAut: "E",       // Electrónico
                codAut: Convert.ToInt64(resultado.CAE));
            }

            if (resultado.CAE == "")
            {
                ventaBLL.UpdateEstado("ANULADO", VentaID);
                return "error";
            }
            else
            {
                ventaBLL.InsertCAE(VentaID, resultado.CAE, resultado.VencimientoCAE, Convert.ToInt64(resultado.NumeroComprobante), qrUrl, resultado.PuntoVenta, resultado.CbteTipo);
                ventaBLL.UpdateEstado("EMITIDO", VentaID);
                return "Valido";
            }

        }
        #endregion

        #region Otras Funciones
        private void cmbCuotas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCuotas.SelectedItem != null)
            {
                if(_tipo == "FCB" || _tipo == "FCA")
                {
                    int cuotas = int.Parse(cmbCuotas.SelectedItem.ToString());
                    decimal recargo = recargosCuotas.ContainsKey(cuotas) ? recargosCuotas[cuotas] : 0m;

                    decimal montoConRecargo = montoBase + (montoBase * recargo / 100);
                    decimal valorCuota = montoConRecargo / cuotas;

                    // 🔹 Mostrar solo en el total, no tocar el monto ingresado
                    txtMontoTotal.Text = montoConRecargo.ToString("N2", new CultureInfo("es-AR"));
                    txtMontoIngresado.Text = montoConRecargo.ToString("N2", new CultureInfo("es-AR"));

                    MessageBox.Show($"Monto con recargo: {montoConRecargo:0,00}\n" +
                                    $"Valor por cuota ({cuotas}): {valorCuota:0,00}");
                }
                else
                {
                    int cuotas = int.Parse(cmbCuotas.SelectedItem.ToString());
                    decimal montoConRecargo = montoBase;
                    decimal valorCuota = montoConRecargo / cuotas;

                    MessageBox.Show($"Monto con recargo: {txtMontoTotal.Text:0,00}\n" +
                                  $"Valor por cuota ({cuotas}): {valorCuota:0,00}");
                }    
            }
        }

        private void md_formaPago_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;

            cmbFormaPago.Focus();

            // 🔹 (Opcional) asegurate que se vea en blanco al inicio
            if (cmbFormaPago is Guna.UI2.WinForms.Guna2ComboBox gunaCmb)
                gunaCmb.FillColor = Color.White;
            else
                cmbFormaPago.BackColor = Color.White;

            // 🔹 Abrir el combo automáticamente al mostrar el formulario
            cmbFormaPago.DroppedDown = true;
        }

        private void txtMontoIngresado_TextChanged(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMontoIngresado.Text, out decimal monto))
            {
                txtMontoIngresado.Text = "0,00";
            }
        }

        private void dgvPagos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Si hizo click en la columna de eliminar (y no en el header)
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvPagos.Columns["Eliminar"].Index)
            {
                var result = MessageBox.Show("¿Seguro que desea eliminar este pago?",
                                             "Confirmar eliminación",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dgvPagos.Rows.RemoveAt(e.RowIndex);

                    // recalcular montos después de eliminar
                    RecalcularTotales();
                }
            }
        }

        private void RecalcularTotales()
        {
            decimal pagado = 0;
            foreach (DataGridViewRow row in dgvPagos.Rows)
            {
                pagado += Convert.ToDecimal(row.Cells["Monto"].Value);
            }

            Restante = Total - pagado;

            if (Restante >= 0)
            {
                txtRestante.Text = Restante.ToString("N2", new CultureInfo("es-AR"));
                txtVuelto.Text = "0,00";
            }
            else
            {
                txtRestante.Text = "0,00";
                txtVuelto.Text = Math.Abs(Restante).ToString("N2", new CultureInfo("es-AR"));
            }
        }

        #endregion

        private void dgvPagos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void timerQR_Tick(object sender, EventArgs e)
        {
            if (PagoQRBuffer.HayPago)
            {
                timerQR.Stop();

                dgvPagos.Rows.Add(
                    PagoQRBuffer.Metodo,     // QR o POS
                    PagoQRBuffer.Monto.ToString("N2"),
                    "-",
                    "-",
                    PagoQRBuffer.PagoId
                );

                PagoQRBuffer.HayPago = false;

                RecalcularTotales();

                MessageBox.Show(
                    $"💳 PAGO {PagoQRBuffer.Metodo} APROBADO",
                    "Mercado Pago",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

    }
}
