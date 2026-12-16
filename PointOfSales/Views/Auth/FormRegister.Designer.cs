namespace PointOfSales.Views.Auth
{
    partial class FormRegister
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelBrand = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblFeature3 = new System.Windows.Forms.Label();
            this.lblFeature2 = new System.Windows.Forms.Label();
            this.lblFeature1 = new System.Windows.Forms.Label();
            this.lblBrandDesc = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.lblBrandBadge = new System.Windows.Forms.Label();
            this.panelForm = new System.Windows.Forms.Panel();
            this.flpLoginLink = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHaveAccount = new System.Windows.Forms.Label();
            this.lnkLogin = new System.Windows.Forms.LinkLabel();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.panelConfirmPassBox = new System.Windows.Forms.Panel();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.panelPassBox = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.panelUserBox = new System.Windows.Forms.Panel();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.panelFullNameBox = new System.Windows.Forms.Panel();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelBrand.SuspendLayout();
            this.panelForm.SuspendLayout();
            this.flpLoginLink.SuspendLayout();
            this.panelConfirmPassBox.SuspendLayout();
            this.panelPassBox.SuspendLayout();
            this.panelUserBox.SuspendLayout();
            this.panelFullNameBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelBrand
            // 
            this.panelBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelBrand.Controls.Add(this.lblVersion);
            this.panelBrand.Controls.Add(this.lblFeature3);
            this.panelBrand.Controls.Add(this.lblFeature2);
            this.panelBrand.Controls.Add(this.lblFeature1);
            this.panelBrand.Controls.Add(this.lblBrandDesc);
            this.panelBrand.Controls.Add(this.lblBrandTitle);
            this.panelBrand.Controls.Add(this.lblBrandBadge);
            this.panelBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelBrand.Location = new System.Drawing.Point(0, 0);
            this.panelBrand.Name = "panelBrand";
            this.panelBrand.Padding = new System.Windows.Forms.Padding(32);
            this.panelBrand.Size = new System.Drawing.Size(380, 620);
            this.panelBrand.TabIndex = 0;
            this.panelBrand.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.panelBrand.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.panelBrand.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblVersion.AutoSize = true;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(254)))));
            this.lblVersion.Location = new System.Drawing.Point(34, 568);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(217, 23);
            this.lblVersion.TabIndex = 6;
            this.lblVersion.Text = "v1.0  •  Final Project POS";
            // 
            // lblFeature3
            // 
            this.lblFeature3.AutoSize = true;
            this.lblFeature3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFeature3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblFeature3.Location = new System.Drawing.Point(34, 372);
            this.lblFeature3.Name = "lblFeature3";
            this.lblFeature3.Size = new System.Drawing.Size(320, 25);
            this.lblFeature3.TabIndex = 5;
            this.lblFeature3.Text = "✓  Keamanan kata sandi tervalidasi";
            // 
            // lblFeature2
            // 
            this.lblFeature2.AutoSize = true;
            this.lblFeature2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFeature2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblFeature2.Location = new System.Drawing.Point(34, 336);
            this.lblFeature2.Name = "lblFeature2";
            this.lblFeature2.Size = new System.Drawing.Size(320, 25);
            this.lblFeature2.TabIndex = 4;
            this.lblFeature2.Text = "✓  Pengaturan hak akses Admin & Kasir";
            // 
            // lblFeature1
            // 
            this.lblFeature1.AutoSize = true;
            this.lblFeature1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFeature1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblFeature1.Location = new System.Drawing.Point(34, 300);
            this.lblFeature1.Name = "lblFeature1";
            this.lblFeature1.Size = new System.Drawing.Size(320, 25);
            this.lblFeature1.TabIndex = 3;
            this.lblFeature1.Text = "✓  Pendaftaran akun pengguna cepat";
            // 
            // lblBrandDesc
            // 
            this.lblBrandDesc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBrandDesc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblBrandDesc.Location = new System.Drawing.Point(34, 198);
            this.lblBrandDesc.Name = "lblBrandDesc";
            this.lblBrandDesc.Size = new System.Drawing.Size(300, 68);
            this.lblBrandDesc.TabIndex = 2;
            this.lblBrandDesc.Text = "Buat akun kasir atau admin baru untuk mengakses sistem kasir dan manajemen toko.";
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(31, 140);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(311, 60);
            this.lblBrandTitle.TabIndex = 1;
            this.lblBrandTitle.Text = "KASIRKU POS";
            // 
            // lblBrandBadge
            // 
            this.lblBrandBadge.AutoSize = true;
            this.lblBrandBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lblBrandBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBrandBadge.ForeColor = System.Drawing.Color.White;
            this.lblBrandBadge.Location = new System.Drawing.Point(35, 100);
            this.lblBrandBadge.Name = "lblBrandBadge";
            this.lblBrandBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblBrandBadge.Size = new System.Drawing.Size(205, 31);
            this.lblBrandBadge.TabIndex = 0;
            this.lblBrandBadge.Text = "RETAIL & MINIMARKET";
            this.lblBrandBadge.UseMnemonic = false;
            // 
            // panelForm
            // 
            this.panelForm.BackColor = System.Drawing.Color.White;
            this.panelForm.Controls.Add(this.flpLoginLink);
            this.panelForm.Controls.Add(this.btnRegister);
            this.panelForm.Controls.Add(this.lblError);
            this.panelForm.Controls.Add(this.chkShowPassword);
            this.panelForm.Controls.Add(this.panelConfirmPassBox);
            this.panelForm.Controls.Add(this.lblConfirmPassword);
            this.panelForm.Controls.Add(this.panelPassBox);
            this.panelForm.Controls.Add(this.lblPassword);
            this.panelForm.Controls.Add(this.cmbRole);
            this.panelForm.Controls.Add(this.lblRole);
            this.panelForm.Controls.Add(this.panelUserBox);
            this.panelForm.Controls.Add(this.lblUsername);
            this.panelForm.Controls.Add(this.panelFullNameBox);
            this.panelForm.Controls.Add(this.lblFullName);
            this.panelForm.Controls.Add(this.lblSubtitle);
            this.panelForm.Controls.Add(this.lblTitle);
            this.panelForm.Controls.Add(this.btnClose);
            this.panelForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelForm.Location = new System.Drawing.Point(380, 0);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(500, 620);
            this.panelForm.TabIndex = 1;
            this.panelForm.MouseDown += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseDown);
            this.panelForm.MouseMove += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseMove);
            this.panelForm.MouseUp += new System.Windows.Forms.MouseEventHandler(this.DragArea_MouseUp);
            // 
            // flpLoginLink
            // 
            this.flpLoginLink.AutoSize = true;
            this.flpLoginLink.Controls.Add(this.lblHaveAccount);
            this.flpLoginLink.Controls.Add(this.lnkLogin);
            this.flpLoginLink.Location = new System.Drawing.Point(56, 566);
            this.flpLoginLink.Name = "flpLoginLink";
            this.flpLoginLink.Size = new System.Drawing.Size(260, 26);
            this.flpLoginLink.TabIndex = 16;
            // 
            // lblHaveAccount
            // 
            this.lblHaveAccount.AutoSize = true;
            this.lblHaveAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHaveAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblHaveAccount.Location = new System.Drawing.Point(0, 0);
            this.lblHaveAccount.Margin = new System.Windows.Forms.Padding(0);
            this.lblHaveAccount.Name = "lblHaveAccount";
            this.lblHaveAccount.Size = new System.Drawing.Size(145, 25);
            this.lblHaveAccount.TabIndex = 0;
            this.lblHaveAccount.Text = "Sudah punya akun?";
            // 
            // lnkLogin
            // 
            this.lnkLogin.AutoSize = true;
            this.lnkLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lnkLogin.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkLogin.Location = new System.Drawing.Point(149, 0);
            this.lnkLogin.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lnkLogin.Name = "lnkLogin";
            this.lnkLogin.Size = new System.Drawing.Size(108, 25);
            this.lnkLogin.TabIndex = 1;
            this.lnkLogin.TabStop = true;
            this.lnkLogin.Text = "Masuk di sini";
            this.lnkLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogin_LinkClicked);
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(56, 510);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(388, 44);
            this.btnRegister.TabIndex = 15;
            this.btnRegister.Text = "Daftar Akun";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(56, 482);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(100, 25);
            this.lblError.TabIndex = 14;
            this.lblError.Text = "Pesan error";
            this.lblError.Visible = false;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkShowPassword.Location = new System.Drawing.Point(56, 452);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(199, 29);
            this.chkShowPassword.TabIndex = 13;
            this.chkShowPassword.Text = "Tampilkan password";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // panelConfirmPassBox
            // 
            this.panelConfirmPassBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelConfirmPassBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelConfirmPassBox.Controls.Add(this.txtConfirmPassword);
            this.panelConfirmPassBox.Location = new System.Drawing.Point(56, 406);
            this.panelConfirmPassBox.Name = "panelConfirmPassBox";
            this.panelConfirmPassBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 5);
            this.panelConfirmPassBox.Size = new System.Drawing.Size(388, 38);
            this.panelConfirmPassBox.TabIndex = 12;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtConfirmPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(10, 7);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(366, 27);
            this.txtConfirmPassword.TabIndex = 0;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblConfirmPassword.Location = new System.Drawing.Point(56, 382);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(185, 25);
            this.lblConfirmPassword.TabIndex = 11;
            this.lblConfirmPassword.Text = "Konfirmasi Password";
            // 
            // panelPassBox
            // 
            this.panelPassBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelPassBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelPassBox.Controls.Add(this.txtPassword);
            this.panelPassBox.Location = new System.Drawing.Point(56, 336);
            this.panelPassBox.Name = "panelPassBox";
            this.panelPassBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 5);
            this.panelPassBox.Size = new System.Drawing.Size(388, 38);
            this.panelPassBox.TabIndex = 10;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.Location = new System.Drawing.Point(10, 7);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(366, 27);
            this.txtPassword.TabIndex = 0;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPassword.Location = new System.Drawing.Point(56, 312);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(91, 25);
            this.lblPassword.TabIndex = 9;
            this.lblPassword.Text = "Password";
            // 
            // cmbRole
            // 
            this.cmbRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "Admin",
            "Kasir"});
            this.cmbRole.Location = new System.Drawing.Point(56, 272);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.SelectedIndex = 1;
            this.cmbRole.Size = new System.Drawing.Size(388, 36);
            this.cmbRole.TabIndex = 8;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRole.Location = new System.Drawing.Point(56, 248);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(48, 25);
            this.lblRole.TabIndex = 7;
            this.lblRole.Text = "Role";
            // 
            // panelUserBox
            // 
            this.panelUserBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelUserBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelUserBox.Controls.Add(this.txtUsername);
            this.panelUserBox.Location = new System.Drawing.Point(56, 202);
            this.panelUserBox.Name = "panelUserBox";
            this.panelUserBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 5);
            this.panelUserBox.Size = new System.Drawing.Size(388, 38);
            this.panelUserBox.TabIndex = 6;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.Location = new System.Drawing.Point(10, 7);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(366, 27);
            this.txtUsername.TabIndex = 0;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUsername.Location = new System.Drawing.Point(56, 178);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(98, 25);
            this.lblUsername.TabIndex = 5;
            this.lblUsername.Text = "Username";
            // 
            // panelFullNameBox
            // 
            this.panelFullNameBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelFullNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFullNameBox.Controls.Add(this.txtFullName);
            this.panelFullNameBox.Location = new System.Drawing.Point(56, 132);
            this.panelFullNameBox.Name = "panelFullNameBox";
            this.panelFullNameBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 5);
            this.panelFullNameBox.Size = new System.Drawing.Size(388, 38);
            this.panelFullNameBox.TabIndex = 4;
            // 
            // txtFullName
            // 
            this.txtFullName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFullName.Location = new System.Drawing.Point(10, 7);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(366, 27);
            this.txtFullName.TabIndex = 0;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblFullName.Location = new System.Drawing.Point(56, 108);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(134, 25);
            this.lblFullName.TabIndex = 3;
            this.lblFullName.Text = "Nama Lengkap";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(56, 72);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(394, 25);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Lengkapi data di bawah untuk mendaftar akun.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(52, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(260, 48);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Buat Akun Baru";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(454, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(36, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormRegister
            // 
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 620);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormRegister";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Daftar Akun - KASIRKU POS";
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormRegister_Paint);
            this.panelBrand.ResumeLayout(false);
            this.panelBrand.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            this.flpLoginLink.ResumeLayout(false);
            this.flpLoginLink.PerformLayout();
            this.panelConfirmPassBox.ResumeLayout(false);
            this.panelConfirmPassBox.PerformLayout();
            this.panelPassBox.ResumeLayout(false);
            this.panelPassBox.PerformLayout();
            this.panelUserBox.ResumeLayout(false);
            this.panelUserBox.PerformLayout();
            this.panelFullNameBox.ResumeLayout(false);
            this.panelFullNameBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBrand;
        private System.Windows.Forms.Label lblBrandBadge;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandDesc;
        private System.Windows.Forms.Label lblFeature1;
        private System.Windows.Forms.Label lblFeature2;
        private System.Windows.Forms.Label lblFeature3;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Panel panelFullNameBox;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Panel panelUserBox;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel panelPassBox;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Panel panelConfirmPassBox;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.FlowLayoutPanel flpLoginLink;
        private System.Windows.Forms.Label lblHaveAccount;
        private System.Windows.Forms.LinkLabel lnkLogin;
    }
}
