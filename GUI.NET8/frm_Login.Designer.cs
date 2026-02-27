namespace Markbal
{
    partial class frm_Login
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Login));
            mainTableLayout = new TableLayoutPanel();
            leftPanel = new Panel();
            btnRegistrate = new Button();
            lblNoAccount = new Label();
            pictureBoxLogo = new PictureBox();
            lblWelcomeLeft = new Label();
            rightPanel = new Panel();
            loginContainer = new Panel();
            btnClose = new Button();
            lblWelcome = new Label();
            userContainer = new Panel();
            txtUserName = new TextBox();
            lblUser = new Label();
            passwordContainer = new Panel();
            txtPassword = new TextBox();
            lblPassword = new Label();
            optionsContainer = new Panel();
            chkRememberMe = new CheckBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            footerContainer = new Panel();
            pictureBoxFooter = new PictureBox();
            ErrorProvider = new ErrorProvider(components);
            mainTableLayout.SuspendLayout();
            leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            rightPanel.SuspendLayout();
            loginContainer.SuspendLayout();
            userContainer.SuspendLayout();
            passwordContainer.SuspendLayout();
            optionsContainer.SuspendLayout();
            footerContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFooter).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).BeginInit();
            SuspendLayout();
            // 
            // mainTableLayout
            // 
            mainTableLayout.ColumnCount = 2;
            mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            mainTableLayout.Controls.Add(leftPanel, 0, 0);
            mainTableLayout.Controls.Add(rightPanel, 1, 0);
            mainTableLayout.Dock = DockStyle.Fill;
            mainTableLayout.Location = new Point(0, 0);
            mainTableLayout.Margin = new Padding(0);
            mainTableLayout.Name = "mainTableLayout";
            mainTableLayout.RowCount = 1;
            mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTableLayout.Size = new Size(800, 500);
            mainTableLayout.TabIndex = 0;
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(30, 30, 30);
            leftPanel.Controls.Add(btnRegistrate);
            leftPanel.Controls.Add(lblNoAccount);
            leftPanel.Controls.Add(pictureBoxLogo);
            leftPanel.Controls.Add(lblWelcomeLeft);
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Location = new Point(0, 0);
            leftPanel.Margin = new Padding(0);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(30);
            leftPanel.Size = new Size(320, 500);
            leftPanel.TabIndex = 0;
            // 
            // btnRegistrate
            // 
            btnRegistrate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnRegistrate.BackColor = Color.Transparent;
            btnRegistrate.Cursor = Cursors.Hand;
            btnRegistrate.FlatAppearance.BorderColor = Color.White;
            btnRegistrate.FlatAppearance.BorderSize = 2;
            btnRegistrate.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 30);
            btnRegistrate.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 20);
            btnRegistrate.FlatStyle = FlatStyle.Flat;
            btnRegistrate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrate.ForeColor = Color.White;
            btnRegistrate.Location = new Point(30, 420);
            btnRegistrate.Name = "btnRegistrate";
            btnRegistrate.Size = new Size(260, 45);
            btnRegistrate.TabIndex = 3;
            btnRegistrate.Text = "CREAR CUENTA";
            btnRegistrate.UseVisualStyleBackColor = false;
            btnRegistrate.Visible = false;
            // 
            // lblNoAccount
            // 
            lblNoAccount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblNoAccount.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoAccount.ForeColor = Color.White;
            lblNoAccount.Location = new Point(30, 390);
            lblNoAccount.Name = "lblNoAccount";
            lblNoAccount.Size = new Size(260, 25);
            lblNoAccount.TabIndex = 2;
            lblNoAccount.Text = "¿No tienes cuenta?";
            lblNoAccount.TextAlign = ContentAlignment.MiddleCenter;
            lblNoAccount.Visible = false;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Anchor = AnchorStyles.None;
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(85, 180);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(150, 118);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 1;
            pictureBoxLogo.TabStop = false;
            // 
            // lblWelcomeLeft
            // 
            lblWelcomeLeft.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWelcomeLeft.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeLeft.ForeColor = Color.White;
            lblWelcomeLeft.Location = new Point(30, 80);
            lblWelcomeLeft.Name = "lblWelcomeLeft";
            lblWelcomeLeft.Size = new Size(260, 80);
            lblWelcomeLeft.TabIndex = 0;
            lblWelcomeLeft.Text = "Bienvenido a VACC";
            lblWelcomeLeft.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.FromArgb(248, 249, 250);
            rightPanel.Controls.Add(loginContainer);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(320, 0);
            rightPanel.Margin = new Padding(0);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(40);
            rightPanel.Size = new Size(480, 500);
            rightPanel.TabIndex = 1;
            rightPanel.Paint += rightPanel_Paint;
            // 
            // loginContainer
            // 
            loginContainer.Anchor = AnchorStyles.None;
            loginContainer.BackColor = Color.White;
            loginContainer.Controls.Add(btnClose);
            loginContainer.Controls.Add(lblWelcome);
            loginContainer.Controls.Add(userContainer);
            loginContainer.Controls.Add(passwordContainer);
            loginContainer.Controls.Add(optionsContainer);
            loginContainer.Controls.Add(btnLogin);
            loginContainer.Controls.Add(footerContainer);
            loginContainer.Location = new Point(60, 50);
            loginContainer.MaximumSize = new Size(400, 450);
            loginContainer.MinimumSize = new Size(300, 400);
            loginContainer.Name = "loginContainer";
            loginContainer.Padding = new Padding(30);
            loginContainer.Size = new Size(360, 400);
            loginContainer.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 53, 69);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 215, 218);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.FromArgb(108, 117, 125);
            btnClose.Location = new Point(320, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(30, 30);
            btnClose.TabIndex = 6;
            btnClose.Text = "×";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(52, 58, 64);
            lblWelcome.Location = new Point(30, 50);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(300, 50);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Iniciar Sesión";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // userContainer
            // 
            userContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            userContainer.Controls.Add(txtUserName);
            userContainer.Controls.Add(lblUser);
            userContainer.Location = new Point(30, 120);
            userContainer.Name = "userContainer";
            userContainer.Size = new Size(300, 70);
            userContainer.TabIndex = 1;
            // 
            // txtUserName
            // 
            txtUserName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUserName.BackColor = Color.White;
            txtUserName.BorderStyle = BorderStyle.FixedSingle;
            txtUserName.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.ForeColor = Color.FromArgb(52, 58, 64);
            txtUserName.Location = new Point(0, 25);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(300, 32);
            txtUserName.TabIndex = 1;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.ForeColor = Color.FromArgb(108, 117, 125);
            lblUser.Location = new Point(0, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(67, 21);
            lblUser.TabIndex = 0;
            lblUser.Text = "Usuario:";
            // 
            // passwordContainer
            // 
            passwordContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            passwordContainer.Controls.Add(txtPassword);
            passwordContainer.Controls.Add(lblPassword);
            passwordContainer.Location = new Point(30, 200);
            passwordContainer.Name = "passwordContainer";
            passwordContainer.Size = new Size(300, 70);
            passwordContainer.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(52, 58, 64);
            txtPassword.Location = new Point(0, 25);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(300, 32);
            txtPassword.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPassword.ForeColor = Color.FromArgb(108, 117, 125);
            lblPassword.Location = new Point(0, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(92, 21);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Contraseña:";
            // 
            // optionsContainer
            // 
            optionsContainer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            optionsContainer.Controls.Add(chkRememberMe);
            optionsContainer.Controls.Add(chkShowPassword);
            optionsContainer.Location = new Point(30, 280);
            optionsContainer.Name = "optionsContainer";
            optionsContainer.Size = new Size(300, 30);
            optionsContainer.TabIndex = 3;
            // 
            // chkRememberMe
            // 
            chkRememberMe.AutoSize = true;
            chkRememberMe.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkRememberMe.ForeColor = Color.FromArgb(108, 117, 125);
            chkRememberMe.Location = new Point(0, 5);
            chkRememberMe.Name = "chkRememberMe";
            chkRememberMe.Size = new Size(101, 23);
            chkRememberMe.TabIndex = 0;
            chkRememberMe.Text = "Recordarme";
            chkRememberMe.UseVisualStyleBackColor = true;
            chkRememberMe.Visible = false;
            // 
            // chkShowPassword
            // 
            chkShowPassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.FromArgb(108, 117, 125);
            chkShowPassword.Location = new Point(152, 5);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(148, 23);
            chkShowPassword.TabIndex = 1;
            chkShowPassword.Text = "Mostrar contraseña";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLogin.BackColor = Color.FromArgb(30, 30, 30);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.FromArgb(54, 124, 206);
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 134, 216);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(30, 320);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 45);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "INICIAR SESIÓN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // footerContainer
            // 
            footerContainer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            footerContainer.Controls.Add(pictureBoxFooter);
            footerContainer.Location = new Point(200, 370);
            footerContainer.Name = "footerContainer";
            footerContainer.Size = new Size(130, 25);
            footerContainer.TabIndex = 5;
            // 
            // pictureBoxFooter
            // 
            pictureBoxFooter.Dock = DockStyle.Fill;
            pictureBoxFooter.Location = new Point(0, 0);
            pictureBoxFooter.Name = "pictureBoxFooter";
            pictureBoxFooter.Size = new Size(130, 25);
            pictureBoxFooter.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFooter.TabIndex = 0;
            pictureBoxFooter.TabStop = false;
            // 
            // ErrorProvider
            // 
            ErrorProvider.ContainerControl = this;
            // 
            // frm_Login
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(800, 500);
            Controls.Add(mainTableLayout);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1200, 700);
            MinimumSize = new Size(600, 400);
            Name = "frm_Login";
            StartPosition = FormStartPosition.CenterScreen;
            Load += frm_Login_Load;
            Shown += frm_Login_Shown;
            mainTableLayout.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            rightPanel.ResumeLayout(false);
            loginContainer.ResumeLayout(false);
            userContainer.ResumeLayout(false);
            userContainer.PerformLayout();
            passwordContainer.ResumeLayout(false);
            passwordContainer.PerformLayout();
            optionsContainer.ResumeLayout(false);
            optionsContainer.PerformLayout();
            footerContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxFooter).EndInit();
            ((System.ComponentModel.ISupportInitialize)ErrorProvider).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainTableLayout;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Button btnRegistrate;
        private System.Windows.Forms.Label lblNoAccount;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label lblWelcomeLeft;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel loginContainer;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel userContainer;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel passwordContainer;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel optionsContainer;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Panel footerContainer;
        private System.Windows.Forms.PictureBox pictureBoxFooter;
        private System.Windows.Forms.ErrorProvider ErrorProvider;
    }
}

