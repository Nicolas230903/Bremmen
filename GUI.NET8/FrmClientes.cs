using BE;
using BE.Afip;
using BLL.AFIP;
using BLL.Negocio;
using BLL.NET8.Negocio;
using Guna.UI2.WinForms;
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

namespace VACC
{
    public partial class FrmClientes : Form, IconfirmarSalida
    {
        BLL_Clientes pers = new BLL_Clientes();
        private BindingSource bindingSource = new BindingSource();
        BLL_Vendedor bllvendedor = new BLL_Vendedor();
        DataTable dt;
        public bool hayCambios = false;
        private bool cargando = false;
        public FrmClientes()
        {
            InitializeComponent();
            CargarVendedodres();
            CargarTiposDocumentos();
            CargarCondicionIVA();

            txtPais.Text = "Argentina";
        }

        void CargarVendedodres()
        {
            DataTable dtv = bllvendedor.GetVendedores();
            cmbVendedor.DataSource = dtv;
            cmbVendedor.DisplayMember = "Nombre";
            cmbVendedor.ValueMember = "Vendedor_ID";
        }
        private void CargarTiposDocumentos()
        {
            List<OpcionCombo> lista = new List<OpcionCombo>
            {
                new OpcionCombo { Valor = 80, Texto = "CUIT" },
                new OpcionCombo { Valor = 86, Texto = "CUIL" },
                new OpcionCombo { Valor = 87, Texto = "CDI" },
                new OpcionCombo { Valor = 89, Texto = "LE (Libreta de Enrolamiento)" },
                new OpcionCombo { Valor = 90, Texto = "LC (Libreta Cívica)" },
                new OpcionCombo { Valor = 96, Texto = "DNI" },
                new OpcionCombo { Valor = 99, Texto = "Sin Identificar" }
            };

            cmbTipoDoc.DataSource = lista;
            cmbTipoDoc.DisplayMember = "Texto";
            cmbTipoDoc.ValueMember = "Valor";
        }
        private void GetClientes()
        {
            cargando = true;

            dt = pers.GetAllClientes();
            bindingSource.DataSource = dt;
            dtgvClientes.DataSource = bindingSource;

            dtgvClientes.Columns["Cliente_ID"].Visible = false;
            dtgvClientes.Columns["Activo"].Visible = false;
            dtgvClientes.Columns["Rubro_ID"].Visible = false;
            dtgvClientes.Columns["EsMinorista"].Visible = false;

            if (dtgvClientes.Columns.Contains("Codigo"))
            {
                dtgvClientes.Columns["Codigo"].DisplayIndex = 0;
            }


            if (dtgvClientes.Rows.Count > 0)
            {
                var fila = dtgvClientes.Rows[0];
                fila.ReadOnly = true;
                fila.DefaultCellStyle.BackColor = Color.LightGray;
                fila.DefaultCellStyle.SelectionBackColor = Color.LightGray;
                fila.DefaultCellStyle.ForeColor = Color.Black;
            }

            // 👇 Esto evita que quede el primer registro seleccionado
            dtgvClientes.ClearSelection();
            dtgvClientes.CurrentCell = null;

            cargando = false;
        }
        public bool Errores()
        {
            bool resultado;
            StringBuilder errores = new StringBuilder();

            if (string.IsNullOrEmpty(txtCodigo.Text))
            {
                errores.AppendLine("Por favor, complete el campo Código.");
            }

            //if (string.IsNullOrEmpty(txtCUIT.Text))
            //{
            //    errores.AppendLine("Por favor, complete el campo CUIT.");
            //}

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                errores.AppendLine("Por favor, complete el campo Nombre.");
            }

            if (string.IsNullOrEmpty(txtRsocial.Text))
            {
                errores.AppendLine("Por favor, complete el campo Razón Social.");
            }

            if (errores.Length > 0)
            {
                MessageBox.Show(errores.ToString(), "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                resultado = true;
            }
            else
            {
                resultado = false;
            }

            return resultado;
        }

        private void LimpiarGrillas()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCodigo.Text = "";
            txtCorreo.Text = "";
            txtCUIT.Text = "";
            txtRsocial.Text = "";
            txtDNI.Text = "";
            txtTelefono.Text = "";
            txtProvincia.Text = "";
            txtLocalidad.Text = "";
            txtDireccion.Text = "";
            txtDescuento.Clear();
            cmbIvas.SelectedIndex = -1;
            cmbTipoDoc.SelectedIndex = -1;
            cmbVendedor.SelectedIndex = -1;
            txtCondicionIVA.Clear();
            txtCP.Clear();
        }
        private void CargarCondicionIVA()
        {
            List<OpcionCombo> lista = new List<OpcionCombo>
            {
                new OpcionCombo { Valor = 1, Texto = "Inscripto" },
                new OpcionCombo { Valor = 2, Texto = "Monotributista" },
                new OpcionCombo { Valor = 3, Texto = "Exento" },
                new OpcionCombo { Valor = 4, Texto = "Consumidor Final" }
            };

            cmbIvas.DataSource = lista;
            cmbIvas.DisplayMember = "Texto";
            cmbIvas.ValueMember = "Valor";
        }
        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtBusqueda.Text.Trim();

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
        private void row1Right_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkActivo_Click(object sender, EventArgs e)
        {

        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {

        }

        private void FrmClientes_Load_1(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }

            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += FrmClientes_Shown;

            txtDNI.MaxLength = 8;
            txtCUIT.MaxLength = 11;
            txtTelefono.MaxLength = 10;

            cargando = true;
            chkActivo.Checked = true;
            GetClientes();

            if (dtgvClientes.Columns.Contains("Cliente_ID"))
            {
                dtgvClientes.Columns["Cliente_ID"].Visible = false;
                dtgvClientes.Columns["Vendedor_ID"].Visible = false;

            }

            // 👇 Esto evita que quede seleccionada la primera fila al cargar
            dtgvClientes.ClearSelection();
            cargando = false;

            AplicarEventosFoco(this);
        }


        private void btnDeseleccionar_Click(object sender, EventArgs e)
        {
            LimpiarGrillas();
            txtSaldoInicial.Visible = true;
            dtgvClientes.ClearSelection();
            btnAgregar.Enabled = true;
            txtCodigo.Enabled = true;
            chkActivo.Enabled = true;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClienteID.Text))
            {
                MessageBox.Show("Seleccione un cliente para eliminar.",
                                "Atención",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "¿Está seguro que desea eliminar este cliente?\n\nEl cliente será desactivado.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return; // ❌ cancelado

            try
            {
                Clientes cl = new Clientes
                {
                    Activo = false // baja lógica
                };

                pers.EliminarCliente(cl.Activo, Convert.ToInt32(txtClienteID.Text));

                GetClientes();

                MessageBox.Show("Cliente eliminado correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el cliente.\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            // Validar que todos los campos estén completos
            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("Por favor, complete el campo de nombre.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtCodigo.Text))
            {
                MessageBox.Show("Por favor, complete el campo de código.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //if (string.IsNullOrEmpty(txtDNI.Text) || txtDNI.Text.Length != 8 || !txtDNI.Text.All(char.IsDigit))
            //{
            //    MessageBox.Show("Por favor, ingrese un DNI válido (8 dígitos numéricos).", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //if (string.IsNullOrEmpty(txtCUIT.Text) || txtCUIT.Text.Length != 11 || !txtCUIT.Text.All(char.IsDigit))
            //{
            //    MessageBox.Show("Por favor, ingrese un CUIT válido (11 dígitos numéricos).", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            try
            {
                // Crear el objeto cliente con los datos validados
                Clientes cl = new Clientes
                {
                    Cliente_ID = int.TryParse(txtClienteID.Text, out int id) ? id : 0,
                    Nombre = txtNombre.Text ?? "",
                    Apellido = txtApellido.Text ?? "",
                    Codigo = txtCodigo.Text ?? "",
                    Correo = txtCorreo.Text ?? "",
                    CUIT = txtCUIT.Text ?? "",
                    RazonSocial = txtRsocial.Text ?? "",
                    Activo = chkActivo.Checked,
                    Rubro_ID = 1,
                    Pais = txtPais.Text ?? "",
                    Provincia = txtProvincia.Text ?? "",
                    Localidad = txtLocalidad.Text ?? "",
                    Direccion = txtDireccion.Text ?? "",
                    DNI = txtDNI.Text ?? "",
                    Telefono = txtTelefono.Text ?? "",
                    CP = txtCP.Text ?? "",
                    IvaSituacion = (cmbIvas.SelectedValue as int?) ?? 0,
                    TipoDocumentoAfip = (cmbTipoDoc.SelectedValue as int?) ?? 0,
                    Descuento = decimal.TryParse(txtDescuento.Text, out decimal desc) ? desc : 0m,
                    Vendedor_ID = (cmbVendedor.SelectedValue as int?) ?? 0,
                    Notas = txtNotas.Text ?? ""
                };

                // Modificar el cliente
                pers.ModificarClientes(cl);

                MessageBox.Show("Cliente modificado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Actualizar la lista de clientes
                GetClientes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al modificar el cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Limpiar campos después de la modificación
            LimpiarGrillas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            bool errores = Errores();

            if (errores)
            {
                return;
            }


            //// Validar que el DNI tenga exactamente 8 dígitos y sea numérico
            //if (txtDNI.Text.Length != 8 || !long.TryParse(txtDNI.Text, out _))
            //{
            //    MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            //// Validar que el CUIT tenga exactamente 11 dígitos y sea numérico
            //if (txtCUIT.Text.Length != 11 || !long.TryParse(txtCUIT.Text, out _))
            //{
            //    MessageBox.Show("El CUIT debe tener exactamente 11 dígitos numéricos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}

            // Validar unicidad de los datos
            bool ExisteCodigo = pers.ExisteCodigo(txtCodigo.Text);
            if (ExisteCodigo)
            {
                MessageBox.Show("Este Código de Cliente ya se encuentra registrado. Por favor, ingrese otro.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (txtDNI.Text != "")
            {
                bool ExisteDNI = pers.ExisteDNI(txtDNI.Text);
                if (ExisteDNI)
                {
                    MessageBox.Show("Este DNI del Cliente ya se encuentra registrado. Por favor, ingrese otro.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }

            if (txtCorreo.Text != "")
            {
                bool ExisteCorreo = pers.ExisteCorreo(txtCorreo.Text);
                if (ExisteCorreo)
                {
                    MessageBox.Show("Este Correo del Cliente ya se encuentra registrado. Por favor, ingrese otro.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }


            try
            {
                Clientes cl = new Clientes
                {
                    Nombre = txtNombre.Text ?? "",
                    Apellido = txtApellido.Text ?? "",
                    Codigo = txtCodigo.Text ?? "",
                    Correo = txtCorreo.Text ?? "",
                    CUIT = txtCUIT.Text ?? "",
                    RazonSocial = txtRsocial.Text ?? "",
                    Activo = true,
                    Rubro_ID = 1,
                    DNI = txtDNI.Text ?? "",
                    Telefono = txtTelefono.Text ?? "",
                    EsMinorista = false,
                    Pais = txtPais.Text ?? "",
                    Provincia = txtProvincia.Text ?? "",
                    Localidad = txtLocalidad.Text ?? "",
                    CP = txtCP.Text ?? "",
                    Direccion = txtDireccion.Text ?? "",
                    TipoDocumentoAfip = (cmbTipoDoc.SelectedValue as int?) ?? 0,
                    IvaSituacion = (cmbIvas.SelectedValue as int?) ?? 0,
                    Descuento = decimal.TryParse(txtDescuento.Text, out decimal desc) ? desc : 0m,
                    Vendedor_ID = (cmbVendedor.SelectedValue as int?) ?? 0,
                    SaldoIncial = decimal.TryParse(txtSaldoInicial.Text, out decimal saldo) ? saldo : 0m,
                    Notas = txtNotas.Text ?? ""
                };

                pers.InsertClientes(cl);

                GetClientes();

                MessageBox.Show("Cliente creado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LimpiarGrillas();
        }

        private void dtgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (cargando) return;

            if (dtgvClientes.SelectedRows.Count > 0 &&
                 dtgvClientes.SelectedRows[0].Index == 0)
            {
                dtgvClientes.ClearSelection();
                return;
            }

            if (dtgvClientes.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dtgvClientes.SelectedRows[0];

                string clienteId = SelectedRow.Cells["Cliente_ID"].Value.ToString();
                string Nombre = SelectedRow.Cells["Nombre"].Value.ToString();
                string Apellido = SelectedRow.Cells["Apellido"].Value.ToString();

                string Correo = SelectedRow.Cells["Correo"].Value.ToString();
                string DNI = SelectedRow.Cells["DNI"].Value.ToString();
                string CUIT = SelectedRow.Cells["CUIT"].Value.ToString();
                string Codigo = SelectedRow.Cells["Codigo"].Value.ToString();
                string Activo = SelectedRow.Cells["Activo"].Value.ToString();
                string Rsocial = SelectedRow.Cells["RazonSocial"].Value.ToString();
                string Telefono = SelectedRow.Cells["Telefono"].Value.ToString();
                string Rubro = SelectedRow.Cells["Rubro_ID"].Value.ToString();
                string Pais = SelectedRow.Cells["Pais"].Value.ToString();
                string Provincia = SelectedRow.Cells["Provincia"].Value.ToString();
                string Localidad = SelectedRow.Cells["Localidad"].Value.ToString();
                string Direccion = SelectedRow.Cells["Direccion"].Value.ToString();
                txtCP.Text = SelectedRow.Cells["CP"].Value.ToString();
                int ivaSituacion = Convert.ToInt32(SelectedRow.Cells["IvaSituacion"].Value);
                int tipoDoc = Convert.ToInt32(SelectedRow.Cells["TipoDocumentoAfip"].Value);
                txtDescuento.Text = SelectedRow.Cells["Descuento"].Value.ToString();
                cmbVendedor.SelectedValue = SelectedRow.Cells["Vendedor_ID"].Value;
                txtNotas.Text = SelectedRow.Cells["Notas"].Value.ToString();
                txtSaldoInicial.Visible = false;
                // 🔹 Asigno los combos
                cmbIvas.SelectedValue = ivaSituacion;
                cmbTipoDoc.SelectedValue = tipoDoc;

                if (ivaSituacion == 1)
                {
                    txtCondicionIVA.Text = "Responsable Iscripto";
                }
                else if (ivaSituacion == 2)
                {
                    txtCondicionIVA.Text = "Monotributista";

                }
                else if (ivaSituacion == 3)
                {
                    txtCondicionIVA.Text = "Exento";
                }
                else
                {
                    txtCondicionIVA.Text = "Consumidor Final";
                }


                //cmbTipoDoc.SelectedValue = SelectedRow.Cells["TipoDoc"]

                //cmbIvas.SelectedValue = SelectedRow.Cells["Iva"]

                txtDNI.Text = DNI;
                txtNombre.Text = Nombre;
                txtApellido.Text = Apellido;
                txtCodigo.Text = Codigo;
                txtRsocial.Text = Rsocial;
                chkActivo.Checked = Convert.ToBoolean(Activo);
                txtCorreo.Text = Correo;
                txtCUIT.Text = CUIT;
                txtTelefono.Text = Telefono;
                txtClienteID.Text = clienteId;
                txtPais.Text = Pais;
                txtProvincia.Text = Provincia;
                txtLocalidad.Text = Localidad;
                txtDireccion.Text = Direccion;


                btnAgregar.Enabled = true;


                btnModificar.Enabled = true;
                btnEliminar.Enabled = true;
                txtCodigo.Enabled = false;
            }
        }

        private void btnBuscarCuit_Click(object sender, EventArgs e)
        {
            try
            {
                var cfg = new BLL_AfipConfig().GetDatos();


                AfipConfig.ServiceId = "ws_sr_constancia_inscripcion";

                var afip = new AfipService();
                var ticket = afip.Autenticar("ws_sr_constancia_inscripcion");

                var padron = new AfipWsPadronService();
                var persona = padron.BuscarPersona(ticket, cfg.Cuit.ToString(), long.Parse(txtCUIT.Text));


                if (persona != null)
                {
                    txtRsocial.Text = persona.RazonSocial;
                    txtNombre.Text = persona.Nombre;
                    txtApellido.Text = persona.Apellido;
                    txtCodigo.Text = persona.Nomenclador + persona.NumeroDocumento;
                    txtDNI.Text = persona.NumeroDocumento;
                    txtLocalidad.Text = persona.Localidad;
                    txtProvincia.Text = persona.Provincia;
                    txtCP.Text = persona.CodigoPostal;
                    txtDireccion.Text = persona.Direccion;
                    txtCondicionIVA.Text = persona.CondicionIVA;


                    int condicionIVAValor;

                    switch (persona.CondicionIVA)
                    {
                        case "Responsable Inscripto":
                            condicionIVAValor = 1;
                            break;
                        case "Monotributista":
                            condicionIVAValor = 2;
                            break;
                        case "Exento":
                            condicionIVAValor = 3;
                            break;
                        case "Consumidor Final":
                        default:
                            condicionIVAValor = 4;
                            break;
                    }

                    int tipoDocValor;

                    // Regla simple según condición IVA
                    if (persona.CondicionIVA == "Monotributista" ||
                        persona.CondicionIVA == "Responsable Inscripto" ||
                        persona.CondicionIVA == "Exento")
                    {
                        tipoDocValor = 80; // CUIT
                    }
                    else // Consumidor Final
                    {
                        tipoDocValor = string.IsNullOrEmpty(persona.NumeroDocumento) ? 99 : 96;
                    }

                    cmbIvas.SelectedValue = condicionIVAValor;
                    cmbTipoDoc.SelectedValue = tipoDocValor;
                    txtPais.Text = "Argentina";
                    chkActivo.Checked = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error consultando AFIP: " + ex.Message);
            }
        }

        private void FrmClientes_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // ningún control con foco
            txtBusqueda.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Control ctrl = this.ActiveControl;

            // 🔴 ESCAPE → SIEMPRE vuelve a txtCodigo
            if (keyData == Keys.Home)
            {
                txtCodigo.Focus();
                return true;
            }


            if (ctrl == null)
                return base.ProcessCmdKey(ref msg, keyData);

            if (ctrl is TextBox || ctrl is Guna.UI2.WinForms.Guna2TextBox || ctrl is ComboBox)
            {
                switch (keyData)
                {
                    case Keys.Left:
                        MoverDireccion(ctrl, Direccion.Izquierda);
                        return true;

                    case Keys.Right:
                        MoverDireccion(ctrl, Direccion.Derecha);
                        return true;

                    case Keys.Up:
                        MoverDireccion(ctrl, Direccion.Arriba);
                        return true;

                    case Keys.Down:
                    case Keys.Enter:
                        MoverDireccion(ctrl, Direccion.Abajo);
                        return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private enum Direccion { Izquierda, Derecha, Arriba, Abajo }

        private void MoverDireccion(Control actual, Direccion dir)
        {
            var todos = GetAllControls(this)
                .Where(c =>
                    EsVisibleEnPantalla(c) &&
                    c.Enabled &&
                    c.CanSelect &&
                    !(c is Button) &&
                    !(c is Guna.UI2.WinForms.Guna2Button) &&
                    !(c is DataGridView) &&
                    !(c is CheckBox) &&
                    c != actual
                )
                .ToList();

            var actualPos = actual.PointToScreen(Point.Empty);

            Control candidato = null;
            double mejorDistancia = double.MaxValue;

            foreach (var c in todos)
            {
                var pos = c.PointToScreen(Point.Empty);
                double dx = pos.X - actualPos.X;
                double dy = pos.Y - actualPos.Y;

                bool valido = false;

                switch (dir)
                {
                    case Direccion.Arriba:
                        valido = dy < 0;
                        break;

                    case Direccion.Abajo:
                        valido = dy > 0;
                        break;

                    case Direccion.Izquierda:
                        valido = dx < 0 && Math.Abs(dy) < actual.Height;
                        break;

                    case Direccion.Derecha:
                        valido = dx > 0 && Math.Abs(dy) < actual.Height;
                        break;
                }

                if (!valido) continue;

                double distancia = Math.Sqrt(dx * dx + dy * dy);

                if (distancia < mejorDistancia)
                {
                    mejorDistancia = distancia;
                    candidato = c;
                }
            }

            if (candidato != null)
                candidato.Focus();
        }


        // 🔹 Devuelve todos los controles hijos de un formulario o contenedor
        private IEnumerable<System.Windows.Forms.Control> GetAllControls(System.Windows.Forms.Control container)
        {
            foreach (System.Windows.Forms.Control c in container.Controls)
            {
                yield return c;
                foreach (System.Windows.Forms.Control child in GetAllControls(c))
                    yield return child;
            }
        }

        // 🔹 Verifica visibilidad real (control y todos sus padres)
        private bool EsVisibleEnPantalla(System.Windows.Forms.Control ctrl)
        {
            if (!ctrl.Visible) return false;

            // Si alguno de sus padres está oculto, el control no se debe considerar
            System.Windows.Forms.Control parent = ctrl.Parent;
            while (parent != null)
            {
                if (!parent.Visible)
                    return false;
                parent = parent.Parent;
            }

            return true;
        }

        // 🔹 Asigna eventos de foco a todos los TextBox del formulario
        private void AplicarEventosFoco(System.Windows.Forms.Control parent)
        {
            foreach (System.Windows.Forms.Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Enter += TextBox_Enter;
                    ctrl.Leave += TextBox_Leave;
                }

                // Recorre recursivamente los hijos
                if (ctrl.HasChildren)
                    AplicarEventosFoco(ctrl);
            }
        }

        // 🔹 Evento cuando el TextBox gana foco
        private void TextBox_Enter(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            if (txt != null)
            {
                txt.BackColor = System.Drawing.Color.White; // Fondo blanco activo
            }
        }

        // 🔹 Evento cuando el TextBox pierde foco
        private void TextBox_Leave(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            if (txt != null)
            {
                txt.BackColor = System.Drawing.Color.White; // Amarillo suave
            }
        }

        public bool PuedeCerrar()
        {
            if (!hayCambios)
                return true;

            var result = MessageBox.Show(
                "Hay cambios sin guardar. ¿Seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            return result == DialogResult.Yes;
        }

        private void txtBusqueda_TextChanged_1(object sender, EventArgs e)
        {

            AplicarFiltroGlobal();
        }
    }
}
