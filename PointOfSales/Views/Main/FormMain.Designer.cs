namespace PointOfSales.Views.Main
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelNavMenu = new System.Windows.Forms.Panel();
            this.panelNavIndicator = new System.Windows.Forms.Panel();
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavStok = new System.Windows.Forms.Button();
            this.btnNavKategori = new System.Windows.Forms.Button();
            this.btnNavRiwayat = new System.Windows.Forms.Button();
            this.btnNavProduk = new System.Windows.Forms.Button();
            this.btnNavKasir = new System.Windows.Forms.Button();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.lblMenuCaption = new System.Windows.Forms.Label();
            this.panelSidebarFooter = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblAppSub = new System.Windows.Forms.Label();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.panelTopBar = new System.Windows.Forms.Panel();
            this.flpTopBarRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUserBadge = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.panelSidebar.SuspendLayout();
            this.panelNavMenu.SuspendLayout();
            this.panelSidebarFooter.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTopBar.SuspendLayout();
            this.flpTopBarRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.White;
            this.panelSidebar.Controls.Add(this.panelNavMenu);
            this.panelSidebar.Controls.Add(this.panelSidebarFooter);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(244, 680);
            this.panelSidebar.TabIndex = 0;
            this.panelSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebar_Paint);
            // 
            // panelNavMenu
            // 
            this.panelNavMenu.Controls.Add(this.panelNavIndicator);
            this.panelNavMenu.Controls.Add(this.btnNavUsers);
            this.panelNavMenu.Controls.Add(this.btnNavStok);
            this.panelNavMenu.Controls.Add(this.btnNavKategori);
            this.panelNavMenu.Controls.Add(this.btnNavRiwayat);
            this.panelNavMenu.Controls.Add(this.btnNavProduk);
            this.panelNavMenu.Controls.Add(this.btnNavKasir);
            this.panelNavMenu.Controls.Add(this.btnNavDashboard);
            this.panelNavMenu.Controls.Add(this.lblMenuCaption);
            this.panelNavMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNavMenu.Location = new System.Drawing.Point(0, 74);
            this.panelNavMenu.Name = "panelNavMenu";
            this.panelNavMenu.Size = new System.Drawing.Size(244, 494);
            this.panelNavMenu.TabIndex = 2;
            // 
            // panelNavIndicator
            // 
            this.panelNavIndicator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelNavIndicator.Location = new System.Drawing.Point(12, 48);
            this.panelNavIndicator.Name = "panelNavIndicator";
            this.panelNavIndicator.Size = new System.Drawing.Size(4, 42);
            this.panelNavIndicator.TabIndex = 5;
            // 
            // btnNavUsers
            // 
            this.btnNavUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavUsers.FlatAppearance.BorderSize = 0;
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavUsers.Location = new System.Drawing.Point(12, 329);
            this.btnNavUsers.Name = "btnNavUsers";
            this.btnNavUsers.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavUsers.Size = new System.Drawing.Size(218, 42);
            this.btnNavUsers.TabIndex = 8;
            this.btnNavUsers.Text = "Kelola Pengguna";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsers.UseVisualStyleBackColor = true;
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);
            // 
            // btnNavStok
            // 
            this.btnNavStok.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavStok.FlatAppearance.BorderSize = 0;
            this.btnNavStok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavStok.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavStok.Location = new System.Drawing.Point(12, 235);
            this.btnNavStok.Name = "btnNavStok";
            this.btnNavStok.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavStok.Size = new System.Drawing.Size(218, 42);
            this.btnNavStok.TabIndex = 7;
            this.btnNavStok.Text = "Kartu Stok";
            this.btnNavStok.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavStok.UseVisualStyleBackColor = true;
            this.btnNavStok.Click += new System.EventHandler(this.btnNavStok_Click);
            // 
            // btnNavKategori
            // 
            this.btnNavKategori.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavKategori.FlatAppearance.BorderSize = 0;
            this.btnNavKategori.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavKategori.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavKategori.Location = new System.Drawing.Point(12, 188);
            this.btnNavKategori.Name = "btnNavKategori";
            this.btnNavKategori.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavKategori.Size = new System.Drawing.Size(218, 42);
            this.btnNavKategori.TabIndex = 6;
            this.btnNavKategori.Text = "Kategori Produk";
            this.btnNavKategori.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavKategori.UseVisualStyleBackColor = true;
            this.btnNavKategori.Click += new System.EventHandler(this.btnNavKategori_Click);
            // 
            // btnNavRiwayat
            // 
            this.btnNavRiwayat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavRiwayat.FlatAppearance.BorderSize = 0;
            this.btnNavRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRiwayat.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavRiwayat.Location = new System.Drawing.Point(12, 282);
            this.btnNavRiwayat.Name = "btnNavRiwayat";
            this.btnNavRiwayat.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavRiwayat.Size = new System.Drawing.Size(218, 42);
            this.btnNavRiwayat.TabIndex = 4;
            this.btnNavRiwayat.Text = "Riwayat Transaksi";
            this.btnNavRiwayat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRiwayat.UseVisualStyleBackColor = true;
            this.btnNavRiwayat.Click += new System.EventHandler(this.btnNavRiwayat_Click);
            // 
            // btnNavProduk
            // 
            this.btnNavProduk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProduk.FlatAppearance.BorderSize = 0;
            this.btnNavProduk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProduk.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavProduk.Location = new System.Drawing.Point(12, 141);
            this.btnNavProduk.Name = "btnNavProduk";
            this.btnNavProduk.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavProduk.Size = new System.Drawing.Size(218, 42);
            this.btnNavProduk.TabIndex = 3;
            this.btnNavProduk.Text = "Data Produk";
            this.btnNavProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProduk.UseVisualStyleBackColor = true;
            this.btnNavProduk.Click += new System.EventHandler(this.btnNavProduk_Click);
            // 
            // btnNavKasir
            // 
            this.btnNavKasir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavKasir.FlatAppearance.BorderSize = 0;
            this.btnNavKasir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavKasir.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavKasir.Location = new System.Drawing.Point(12, 94);
            this.btnNavKasir.Name = "btnNavKasir";
            this.btnNavKasir.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavKasir.Size = new System.Drawing.Size(218, 42);
            this.btnNavKasir.TabIndex = 2;
            this.btnNavKasir.Text = "Kasir / Transaksi";
            this.btnNavKasir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavKasir.UseVisualStyleBackColor = true;
            this.btnNavKasir.Click += new System.EventHandler(this.btnNavKasir_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 47);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(218, 42);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Text = "Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.UseVisualStyleBackColor = true;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // lblMenuCaption
            // 
            this.lblMenuCaption.AutoSize = true;
            this.lblMenuCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblMenuCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblMenuCaption.Location = new System.Drawing.Point(18, 20);
            this.lblMenuCaption.Name = "lblMenuCaption";
            this.lblMenuCaption.Size = new System.Drawing.Size(116, 21);
            this.lblMenuCaption.TabIndex = 0;
            this.lblMenuCaption.Text = "MENU UTAMA";
            // 
            // panelSidebarFooter
            // 
            this.panelSidebarFooter.Controls.Add(this.btnLogout);
            this.panelSidebarFooter.Controls.Add(this.lblUserRole);
            this.panelSidebarFooter.Controls.Add(this.lblUserName);
            this.panelSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSidebarFooter.Location = new System.Drawing.Point(0, 568);
            this.panelSidebarFooter.Name = "panelSidebarFooter";
            this.panelSidebarFooter.Size = new System.Drawing.Size(244, 112);
            this.panelSidebarFooter.TabIndex = 1;
            this.panelSidebarFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebarFooter_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(14, 62);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(214, 36);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblUserRole.Location = new System.Drawing.Point(14, 35);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(102, 23);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Role: Admin";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoEllipsis = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUserName.Location = new System.Drawing.Point(14, 14);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(214, 21);
            this.lblUserName.TabIndex = 0;
            this.lblUserName.Text = "Administrator Toko";
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelLogo.Controls.Add(this.lblAppSub);
            this.panelLogo.Controls.Add(this.lblAppTitle);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(244, 74);
            this.panelLogo.TabIndex = 0;
            // 
            // lblAppSub
            // 
            this.lblAppSub.AutoSize = true;
            this.lblAppSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAppSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblAppSub.Location = new System.Drawing.Point(20, 44);
            this.lblAppSub.Name = "lblAppSub";
            this.lblAppSub.Size = new System.Drawing.Size(162, 23);
            this.lblAppSub.TabIndex = 1;
            this.lblAppSub.Text = "Minimarket & Retail";
            this.lblAppSub.UseMnemonic = false;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(17, 9);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(198, 38);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "KASIRKU POS";
            // 
            // panelTopBar
            // 
            this.panelTopBar.BackColor = System.Drawing.Color.White;
            this.panelTopBar.Controls.Add(this.flpTopBarRight);
            this.panelTopBar.Controls.Add(this.lblPageTitle);
            this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopBar.Location = new System.Drawing.Point(244, 0);
            this.panelTopBar.Name = "panelTopBar";
            this.panelTopBar.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.panelTopBar.Size = new System.Drawing.Size(936, 74);
            this.panelTopBar.TabIndex = 1;
            this.panelTopBar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTopBar_Paint);
            // 
            // flpTopBarRight
            // 
            this.flpTopBarRight.AutoSize = true;
            this.flpTopBarRight.Controls.Add(this.lblUserBadge);
            this.flpTopBarRight.Controls.Add(this.lblDateTime);
            this.flpTopBarRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpTopBarRight.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpTopBarRight.Location = new System.Drawing.Point(409, 0);
            this.flpTopBarRight.Name = "flpTopBarRight";
            this.flpTopBarRight.Padding = new System.Windows.Forms.Padding(0, 19, 0, 0);
            this.flpTopBarRight.Size = new System.Drawing.Size(507, 74);
            this.flpTopBarRight.TabIndex = 1;
            this.flpTopBarRight.WrapContents = false;
            // 
            // lblUserBadge
            // 
            this.lblUserBadge.AutoSize = true;
            this.lblUserBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblUserBadge.Location = new System.Drawing.Point(287, 19);
            this.lblUserBadge.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblUserBadge.Name = "lblUserBadge";
            this.lblUserBadge.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.lblUserBadge.Size = new System.Drawing.Size(220, 35);
            this.lblUserBadge.TabIndex = 2;
            this.lblUserBadge.Text = "Administrator (Admin)";
            this.lblUserBadge.UseMnemonic = false;
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDateTime.Location = new System.Drawing.Point(0, 24);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(275, 25);
            this.lblDateTime.TabIndex = 1;
            this.lblDateTime.Text = "Kamis, 10 Des 2026 â€¢ 12:00:00";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPageTitle.Location = new System.Drawing.Point(20, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(283, 37);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard Ringkasan";
            this.lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPageTitle.UseMnemonic = false;
            this.lblPageTitle.Click += new System.EventHandler(this.lblPageTitle_Click);
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(244, 74);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20);
            this.panelContent.Size = new System.Drawing.Size(936, 606);
            this.panelContent.TabIndex = 2;
            // 
            // timerClock
            // 
            this.timerClock.Interval = 1000;
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTopBar);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1060, 640);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KASIRKU POS - Aplikasi Point of Sales Minimarket";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelNavMenu.ResumeLayout(false);
            this.panelNavMenu.PerformLayout();
            this.panelSidebarFooter.ResumeLayout(false);
            this.panelSidebarFooter.PerformLayout();
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            this.panelTopBar.ResumeLayout(false);
            this.panelTopBar.PerformLayout();
            this.flpTopBarRight.ResumeLayout(false);
            this.flpTopBarRight.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Label lblAppSub;
        private System.Windows.Forms.Panel panelSidebarFooter;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelNavMenu;
        private System.Windows.Forms.Label lblMenuCaption;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavKasir;
        private System.Windows.Forms.Button btnNavProduk;
        private System.Windows.Forms.Button btnNavRiwayat;
        private System.Windows.Forms.Button btnNavKategori;
        private System.Windows.Forms.Button btnNavStok;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Panel panelNavIndicator;
        private System.Windows.Forms.Panel panelTopBar;
        private System.Windows.Forms.FlowLayoutPanel flpTopBarRight;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblUserBadge;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Timer timerClock;
    }
}
