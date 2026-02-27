namespace Markbal
{
    partial class frm_Cheques
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbTipoCheque = new System.Windows.Forms.ComboBox();
            this.lblTipoCheque = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.panelAcciones = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnChequesPorVencer = new System.Windows.Forms.Button();
            this.btnVerMovimientos = new System.Windows.Forms.Button();
            this.btnRetirarEfectivo = new System.Windows.Forms.Button();
            this.btnPagarProveedor = new System.Windows.Forms.Button();
            this.btnDepositar = new System.Windows.Forms.Button();
            this.btnNuevoChequeTercero = new System.Windows.Forms.Button();
            this.btnNuevoChequePropio = new System.Windows.Forms.Button();
            this.btnRechazar = new System.Windows.Forms.Button();
            this.panelGrilla = new System.Windows.Forms.Panel();
            this.dgvCheques = new System.Windows.Forms.DataGridView();
            this.panelResumen = new System.Windows.Forms.Panel();
            this.lblChequesTerceros = new System.Windows.Forms.Label();
            this.lblChequesPropios = new System.Windows.Forms.Label();
            this.lblTotalImporte = new System.Windows.Forms.Label();
            this.lblTotalCheques = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            this.panelAcciones.SuspendLayout();
            this.panelGrilla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheques)).BeginInit();
            this.panelResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(144)))), ((int)(((byte)(226)))));
            this.panelHeader.Controls.Add(this.btnActualizar);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(231, 30);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gestión de Cheques";
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.BackColor = System.Drawing.Color.White;
            this.btnActualizar.FlatAppearance.BorderSize = 0;
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnActualizar.Location = new System.Drawing.Point(1100, 15);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(80, 30);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            // 
            // panelFiltros
            // 
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelFiltros.Controls.Add(this.cmbEstado);
            this.panelFiltros.Controls.Add(this.lblEstado);
            this.panelFiltros.Controls.Add(this.cmbTipoCheque);
            this.panelFiltros.Controls.Add(this.lblTipoCheque);
            this.panelFiltros.Controls.Add(this.txtBuscar);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 60);
            this.panelFiltros.Name = "panelFiltros";
            this.panelFiltros.Size = new System.Drawing.Size(1200, 80);
            this.panelFiltros.TabIndex = 1;
            // 
            // cmbEstado
            // 
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Location = new System.Drawing.Point(150, 25);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(150, 23);
            this.cmbEstado.TabIndex = 1;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstado.Location = new System.Drawing.Point(20, 28);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(124, 15);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Estado del Cheque:";
            // 
            // cmbTipoCheque
            // 
            this.cmbTipoCheque.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoCheque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipoCheque.FormattingEnabled = true;
            this.cmbTipoCheque.Location = new System.Drawing.Point(400, 25);
            this.cmbTipoCheque.Name = "cmbTipoCheque";
            this.cmbTipoCheque.Size = new System.Drawing.Size(150, 23);
            this.cmbTipoCheque.TabIndex = 3;
            // 
            // lblTipoCheque
            // 
            this.lblTipoCheque.AutoSize = true;
            this.lblTipoCheque.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTipoCheque.Location = new System.Drawing.Point(320, 28);
            this.lblTipoCheque.Name = "lblTipoCheque";
            this.lblTipoCheque.Size = new System.Drawing.Size(74, 15);
            this.lblTipoCheque.TabIndex = 2;
            this.lblTipoCheque.Text = "Tipo Cheque:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.Location = new System.Drawing.Point(650, 25);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(200, 23);
            this.txtBuscar.TabIndex = 5;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBuscar.Location = new System.Drawing.Point(570, 28);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(74, 15);
            this.lblBuscar.TabIndex = 4;
            this.lblBuscar.Text = "Buscar:";
            // 
            // panelAcciones
            // 
            this.panelAcciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.panelAcciones.Controls.Add(this.btnExportarExcel);
            this.panelAcciones.Controls.Add(this.btnChequesPorVencer);
            this.panelAcciones.Controls.Add(this.btnVerMovimientos);
            this.panelAcciones.Controls.Add(this.btnRetirarEfectivo);
            this.panelAcciones.Controls.Add(this.btnPagarProveedor);
            this.panelAcciones.Controls.Add(this.btnDepositar);
            this.panelAcciones.Controls.Add(this.btnNuevoChequeTercero);
            this.panelAcciones.Controls.Add(this.btnNuevoChequePropio);
            this.panelAcciones.Controls.Add(this.btnRechazar);
            this.panelAcciones.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAcciones.Location = new System.Drawing.Point(0, 140);
            this.panelAcciones.Name = "panelAcciones";
            this.panelAcciones.Size = new System.Drawing.Size(1200, 60);
            this.panelAcciones.TabIndex = 2;
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnExportarExcel.FlatAppearance.BorderSize = 0;
            this.btnExportarExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarExcel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportarExcel.Location = new System.Drawing.Point(1050, 15);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(120, 30);
            this.btnExportarExcel.TabIndex = 8;
            this.btnExportarExcel.Text = "Exportar Excel";
            this.btnExportarExcel.UseVisualStyleBackColor = false;
            // 
            // btnChequesPorVencer
            // 
            this.btnChequesPorVencer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnChequesPorVencer.FlatAppearance.BorderSize = 0;
            this.btnChequesPorVencer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChequesPorVencer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnChequesPorVencer.Location = new System.Drawing.Point(920, 15);
            this.btnChequesPorVencer.Name = "btnChequesPorVencer";
            this.btnChequesPorVencer.Size = new System.Drawing.Size(120, 30);
            this.btnChequesPorVencer.TabIndex = 7;
            this.btnChequesPorVencer.Text = "Por Vencer";
            this.btnChequesPorVencer.UseVisualStyleBackColor = false;
            // 
            // btnVerMovimientos
            // 
            this.btnVerMovimientos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(39)))), ((int)(((byte)(176)))));
            this.btnVerMovimientos.FlatAppearance.BorderSize = 0;
            this.btnVerMovimientos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerMovimientos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVerMovimientos.ForeColor = System.Drawing.Color.White;
            this.btnVerMovimientos.Location = new System.Drawing.Point(790, 15);
            this.btnVerMovimientos.Name = "btnVerMovimientos";
            this.btnVerMovimientos.Size = new System.Drawing.Size(120, 30);
            this.btnVerMovimientos.TabIndex = 6;
            this.btnVerMovimientos.Text = "Ver Movimientos";
            this.btnVerMovimientos.UseVisualStyleBackColor = false;
            // 
            // btnRetirarEfectivo
            // 
            this.btnRetirarEfectivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.btnRetirarEfectivo.FlatAppearance.BorderSize = 0;
            this.btnRetirarEfectivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRetirarEfectivo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRetirarEfectivo.Location = new System.Drawing.Point(660, 15);
            this.btnRetirarEfectivo.Name = "btnRetirarEfectivo";
            this.btnRetirarEfectivo.Size = new System.Drawing.Size(120, 30);
            this.btnRetirarEfectivo.TabIndex = 5;
            this.btnRetirarEfectivo.Text = "Retirar Efectivo";
            this.btnRetirarEfectivo.UseVisualStyleBackColor = false;
            // 
            // btnPagarProveedor
            // 
            this.btnPagarProveedor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnPagarProveedor.FlatAppearance.BorderSize = 0;
            this.btnPagarProveedor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPagarProveedor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPagarProveedor.ForeColor = System.Drawing.Color.White;
            this.btnPagarProveedor.Location = new System.Drawing.Point(530, 15);
            this.btnPagarProveedor.Name = "btnPagarProveedor";
            this.btnPagarProveedor.Size = new System.Drawing.Size(120, 30);
            this.btnPagarProveedor.TabIndex = 4;
            this.btnPagarProveedor.Text = "Pagar Proveedor";
            this.btnPagarProveedor.UseVisualStyleBackColor = false;
            // 
            // btnDepositar
            // 
            this.btnDepositar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnDepositar.FlatAppearance.BorderSize = 0;
            this.btnDepositar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepositar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDepositar.ForeColor = System.Drawing.Color.White;
            this.btnDepositar.Location = new System.Drawing.Point(400, 15);
            this.btnDepositar.Name = "btnDepositar";
            this.btnDepositar.Size = new System.Drawing.Size(120, 30);
            this.btnDepositar.TabIndex = 3;
            this.btnDepositar.Text = "Depositar";
            this.btnDepositar.UseVisualStyleBackColor = false;
            // 
            // btnNuevoChequeTercero
            // 
            this.btnNuevoChequeTercero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.btnNuevoChequeTercero.FlatAppearance.BorderSize = 0;
            this.btnNuevoChequeTercero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoChequeTercero.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevoChequeTercero.ForeColor = System.Drawing.Color.White;
            this.btnNuevoChequeTercero.Location = new System.Drawing.Point(270, 15);
            this.btnNuevoChequeTercero.Name = "btnNuevoChequeTercero";
            this.btnNuevoChequeTercero.Size = new System.Drawing.Size(120, 30);
            this.btnNuevoChequeTercero.TabIndex = 2;
            this.btnNuevoChequeTercero.Text = "Cheque Tercero";
            this.btnNuevoChequeTercero.UseVisualStyleBackColor = false;
            // 
            // btnNuevoChequePropio
            // 
            this.btnNuevoChequePropio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnNuevoChequePropio.FlatAppearance.BorderSize = 0;
            this.btnNuevoChequePropio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevoChequePropio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNuevoChequePropio.ForeColor = System.Drawing.Color.White;
            this.btnNuevoChequePropio.Location = new System.Drawing.Point(140, 15);
            this.btnNuevoChequePropio.Name = "btnNuevoChequePropio";
            this.btnNuevoChequePropio.Size = new System.Drawing.Size(120, 30);
            this.btnNuevoChequePropio.TabIndex = 1;
            this.btnNuevoChequePropio.Text = "Cheque Propio";
            this.btnNuevoChequePropio.UseVisualStyleBackColor = false;
            // 
            // btnRechazar
            // 
            this.btnRechazar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnRechazar.FlatAppearance.BorderSize = 0;
            this.btnRechazar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechazar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnRechazar.ForeColor = System.Drawing.Color.White;
            this.btnRechazar.Location = new System.Drawing.Point(10, 15);
            this.btnRechazar.Name = "btnRechazar";
            this.btnRechazar.Size = new System.Drawing.Size(120, 30);
            this.btnRechazar.TabIndex = 0;
            this.btnRechazar.Text = "Rechazar";
            this.btnRechazar.UseVisualStyleBackColor = false;
            // 
            // panelGrilla
            // 
            this.panelGrilla.Controls.Add(this.dgvCheques);
            this.panelGrilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrilla.Location = new System.Drawing.Point(0, 200);
            this.panelGrilla.Name = "panelGrilla";
            this.panelGrilla.Size = new System.Drawing.Size(1200, 400);
            this.panelGrilla.TabIndex = 3;
            // 
            // dgvCheques
            // 
            this.dgvCheques.AllowUserToAddRows = false;
            this.dgvCheques.AllowUserToDeleteRows = false;
            this.dgvCheques.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCheques.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.dgvCheques.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheques.Location = new System.Drawing.Point(10, 10);
            this.dgvCheques.Name = "dgvCheques";
            this.dgvCheques.ReadOnly = true;
            this.dgvCheques.RowHeadersVisible = false;
            this.dgvCheques.RowTemplate.Height = 24;
            this.dgvCheques.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheques.Size = new System.Drawing.Size(1180, 380);
            this.dgvCheques.TabIndex = 0;
            // 
            // panelResumen
            // 
            this.panelResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelResumen.Controls.Add(this.lblChequesTerceros);
            this.panelResumen.Controls.Add(this.lblChequesPropios);
            this.panelResumen.Controls.Add(this.lblTotalImporte);
            this.panelResumen.Controls.Add(this.lblTotalCheques);
            this.panelResumen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelResumen.Location = new System.Drawing.Point(0, 600);
            this.panelResumen.Name = "panelResumen";
            this.panelResumen.Size = new System.Drawing.Size(1200, 80);
            this.panelResumen.TabIndex = 4;
            // 
            // lblChequesTerceros
            // 
            this.lblChequesTerceros.AutoSize = true;
            this.lblChequesTerceros.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChequesTerceros.ForeColor = System.Drawing.Color.White;
            this.lblChequesTerceros.Location = new System.Drawing.Point(600, 30);
            this.lblChequesTerceros.Name = "lblChequesTerceros";
            this.lblChequesTerceros.Size = new System.Drawing.Size(134, 19);
            this.lblChequesTerceros.TabIndex = 3;
            this.lblChequesTerceros.Text = "Cheques Terceros: 0";
            // 
            // lblChequesPropios
            // 
            this.lblChequesPropios.AutoSize = true;
            this.lblChequesPropios.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChequesPropios.ForeColor = System.Drawing.Color.White;
            this.lblChequesPropios.Location = new System.Drawing.Point(450, 30);
            this.lblChequesPropios.Name = "lblChequesPropios";
            this.lblChequesPropios.Size = new System.Drawing.Size(130, 19);
            this.lblChequesPropios.TabIndex = 2;
            this.lblChequesPropios.Text = "Cheques Propios: 0";
            // 
            // lblTotalImporte
            // 
            this.lblTotalImporte.AutoSize = true;
            this.lblTotalImporte.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalImporte.ForeColor = System.Drawing.Color.White;
            this.lblTotalImporte.Location = new System.Drawing.Point(250, 30);
            this.lblTotalImporte.Name = "lblTotalImporte";
            this.lblTotalImporte.Size = new System.Drawing.Size(129, 19);
            this.lblTotalImporte.TabIndex = 1;
            this.lblTotalImporte.Text = "Total Importe: $0";
            // 
            // lblTotalCheques
            // 
            this.lblTotalCheques.AutoSize = true;
            this.lblTotalCheques.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCheques.ForeColor = System.Drawing.Color.White;
            this.lblTotalCheques.Location = new System.Drawing.Point(50, 30);
            this.lblTotalCheques.Name = "lblTotalCheques";
            this.lblTotalCheques.Size = new System.Drawing.Size(127, 19);
            this.lblTotalCheques.TabIndex = 0;
            this.lblTotalCheques.Text = "Total Cheques: 0";
            // 
            // frm_Cheques
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 680);
            this.Controls.Add(this.panelResumen);
            this.Controls.Add(this.panelGrilla);
            this.Controls.Add(this.panelAcciones);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frm_Cheques";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Cheques";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            this.panelAcciones.ResumeLayout(false);
            this.panelGrilla.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheques)).EndInit();
            this.panelResumen.ResumeLayout(false);
            this.panelResumen.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbTipoCheque;
        private System.Windows.Forms.Label lblTipoCheque;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Panel panelAcciones;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button btnChequesPorVencer;
        private System.Windows.Forms.Button btnVerMovimientos;
        private System.Windows.Forms.Button btnRetirarEfectivo;
        private System.Windows.Forms.Button btnPagarProveedor;
        private System.Windows.Forms.Button btnDepositar;
        private System.Windows.Forms.Button btnNuevoChequeTercero;
        private System.Windows.Forms.Button btnNuevoChequePropio;
        private System.Windows.Forms.Button btnRechazar;
        private System.Windows.Forms.Panel panelGrilla;
        private System.Windows.Forms.DataGridView dgvCheques;
        private System.Windows.Forms.Panel panelResumen;
        private System.Windows.Forms.Label lblChequesTerceros;
        private System.Windows.Forms.Label lblChequesPropios;
        private System.Windows.Forms.Label lblTotalImporte;
        private System.Windows.Forms.Label lblTotalCheques;
    }
}
