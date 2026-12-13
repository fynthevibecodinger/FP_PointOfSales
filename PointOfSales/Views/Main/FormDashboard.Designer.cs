namespace PointOfSales.Views.Main
{
    partial class FormDashboard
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
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.cardStokTipis = new System.Windows.Forms.Panel();
            this.panelAccent4 = new System.Windows.Forms.Panel();
            this.lblSubStokTipis = new System.Windows.Forms.Label();
            this.lblValStokTipis = new System.Windows.Forms.Label();
            this.lblTitleStokTipis = new System.Windows.Forms.Label();
            this.cardProduk = new System.Windows.Forms.Panel();
            this.panelAccent3 = new System.Windows.Forms.Panel();
            this.lblSubProduk = new System.Windows.Forms.Label();
            this.lblValProduk = new System.Windows.Forms.Label();
            this.lblTitleProduk = new System.Windows.Forms.Label();
            this.cardTransaksi = new System.Windows.Forms.Panel();
            this.panelAccent2 = new System.Windows.Forms.Panel();
            this.lblSubTransaksi = new System.Windows.Forms.Label();
            this.lblValTransaksi = new System.Windows.Forms.Label();
            this.lblTitleTransaksi = new System.Windows.Forms.Label();
            this.cardOmzet = new System.Windows.Forms.Panel();
            this.panelAccent1 = new System.Windows.Forms.Panel();
            this.lblSubOmzet = new System.Windows.Forms.Label();
            this.lblValOmzet = new System.Windows.Forms.Label();
            this.lblTitleOmzet = new System.Windows.Forms.Label();
            this.panelBanner = new System.Windows.Forms.Panel();
            this.tlpBanner = new System.Windows.Forms.TableLayoutPanel();
            this.panelBannerText = new System.Windows.Forms.Panel();
            this.lblBannerSub = new System.Windows.Forms.Label();
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.btnQuickKasir = new System.Windows.Forms.Button();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.cardRecentTrx = new System.Windows.Forms.Panel();
            this.dgvRecentTransactions = new System.Windows.Forms.DataGridView();
            this.colTrxInvoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrxTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrxCashier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrxMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrxTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.cardLowStock = new System.Windows.Forms.Panel();
            this.dgvLowStock = new System.Windows.Forms.DataGridView();
            this.colLowCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLowName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLowStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLowUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblLowStockTitle = new System.Windows.Forms.Label();
            this.tlpKpi.SuspendLayout();
            this.cardStokTipis.SuspendLayout();
            this.cardProduk.SuspendLayout();
            this.cardTransaksi.SuspendLayout();
            this.cardOmzet.SuspendLayout();
            this.panelBanner.SuspendLayout();
            this.tlpBanner.SuspendLayout();
            this.panelBannerText.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.cardRecentTrx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).BeginInit();
            this.cardLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpKpi
            // 
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.cardStokTipis, 3, 0);
            this.tlpKpi.Controls.Add(this.cardProduk, 2, 0);
            this.tlpKpi.Controls.Add(this.cardTransaksi, 1, 0);
            this.tlpKpi.Controls.Add(this.cardOmzet, 0, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Location = new System.Drawing.Point(0, 0);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(923, 132);
            this.tlpKpi.TabIndex = 0;
            // 
            // cardStokTipis
            // 
            this.cardStokTipis.BackColor = System.Drawing.Color.White;
            this.cardStokTipis.Controls.Add(this.panelAccent4);
            this.cardStokTipis.Controls.Add(this.lblSubStokTipis);
            this.cardStokTipis.Controls.Add(this.lblValStokTipis);
            this.cardStokTipis.Controls.Add(this.lblTitleStokTipis);
            this.cardStokTipis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardStokTipis.Location = new System.Drawing.Point(698, 4);
            this.cardStokTipis.Margin = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.cardStokTipis.Name = "cardStokTipis";
            this.cardStokTipis.Size = new System.Drawing.Size(225, 114);
            this.cardStokTipis.TabIndex = 3;
            this.cardStokTipis.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // panelAccent4
            // 
            this.panelAccent4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.panelAccent4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccent4.Location = new System.Drawing.Point(0, 0);
            this.panelAccent4.Name = "panelAccent4";
            this.panelAccent4.Size = new System.Drawing.Size(225, 4);
            this.panelAccent4.TabIndex = 3;
            // 
            // lblSubStokTipis
            // 
            this.lblSubStokTipis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubStokTipis.AutoEllipsis = true;
            this.lblSubStokTipis.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubStokTipis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubStokTipis.Location = new System.Drawing.Point(14, 84);
            this.lblSubStokTipis.Name = "lblSubStokTipis";
            this.lblSubStokTipis.Size = new System.Drawing.Size(197, 22);
            this.lblSubStokTipis.TabIndex = 2;
            this.lblSubStokTipis.Text = "Stok â‰¤ 10 perlu restok";
            // 
            // lblValStokTipis
            // 
            this.lblValStokTipis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblValStokTipis.AutoEllipsis = true;
            this.lblValStokTipis.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblValStokTipis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblValStokTipis.Location = new System.Drawing.Point(14, 42);
            this.lblValStokTipis.Name = "lblValStokTipis";
            this.lblValStokTipis.Size = new System.Drawing.Size(197, 38);
            this.lblValStokTipis.TabIndex = 1;
            this.lblValStokTipis.Text = "0 Produk";
            // 
            // lblTitleStokTipis
            // 
            this.lblTitleStokTipis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitleStokTipis.AutoEllipsis = true;
            this.lblTitleStokTipis.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitleStokTipis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleStokTipis.Location = new System.Drawing.Point(14, 16);
            this.lblTitleStokTipis.Name = "lblTitleStokTipis";
            this.lblTitleStokTipis.Size = new System.Drawing.Size(197, 24);
            this.lblTitleStokTipis.TabIndex = 0;
            this.lblTitleStokTipis.Text = "Stok Menipis";
            // 
            // cardProduk
            // 
            this.cardProduk.BackColor = System.Drawing.Color.White;
            this.cardProduk.Controls.Add(this.panelAccent3);
            this.cardProduk.Controls.Add(this.lblSubProduk);
            this.cardProduk.Controls.Add(this.lblValProduk);
            this.cardProduk.Controls.Add(this.lblTitleProduk);
            this.cardProduk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardProduk.Location = new System.Drawing.Point(468, 4);
            this.cardProduk.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.cardProduk.Name = "cardProduk";
            this.cardProduk.Size = new System.Drawing.Size(214, 114);
            this.cardProduk.TabIndex = 2;
            this.cardProduk.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // panelAccent3
            // 
            this.panelAccent3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.panelAccent3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccent3.Location = new System.Drawing.Point(0, 0);
            this.panelAccent3.Name = "panelAccent3";
            this.panelAccent3.Size = new System.Drawing.Size(214, 4);
            this.panelAccent3.TabIndex = 3;
            // 
            // lblSubProduk
            // 
            this.lblSubProduk.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubProduk.AutoEllipsis = true;
            this.lblSubProduk.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubProduk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubProduk.Location = new System.Drawing.Point(14, 84);
            this.lblSubProduk.Name = "lblSubProduk";
            this.lblSubProduk.Size = new System.Drawing.Size(186, 22);
            this.lblSubProduk.TabIndex = 2;
            this.lblSubProduk.Text = "Terdaftar di katalog";
            // 
            // lblValProduk
            // 
            this.lblValProduk.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblValProduk.AutoEllipsis = true;
            this.lblValProduk.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblValProduk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblValProduk.Location = new System.Drawing.Point(14, 42);
            this.lblValProduk.Name = "lblValProduk";
            this.lblValProduk.Size = new System.Drawing.Size(186, 38);
            this.lblValProduk.TabIndex = 1;
            this.lblValProduk.Text = "0 Item";
            // 
            // lblTitleProduk
            // 
            this.lblTitleProduk.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitleProduk.AutoEllipsis = true;
            this.lblTitleProduk.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitleProduk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleProduk.Location = new System.Drawing.Point(14, 16);
            this.lblTitleProduk.Name = "lblTitleProduk";
            this.lblTitleProduk.Size = new System.Drawing.Size(186, 24);
            this.lblTitleProduk.TabIndex = 0;
            this.lblTitleProduk.Text = "Total Produk";
            // 
            // cardTransaksi
            // 
            this.cardTransaksi.BackColor = System.Drawing.Color.White;
            this.cardTransaksi.Controls.Add(this.panelAccent2);
            this.cardTransaksi.Controls.Add(this.lblSubTransaksi);
            this.cardTransaksi.Controls.Add(this.lblValTransaksi);
            this.cardTransaksi.Controls.Add(this.lblTitleTransaksi);
            this.cardTransaksi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTransaksi.Location = new System.Drawing.Point(238, 4);
            this.cardTransaksi.Margin = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.cardTransaksi.Name = "cardTransaksi";
            this.cardTransaksi.Size = new System.Drawing.Size(214, 114);
            this.cardTransaksi.TabIndex = 1;
            this.cardTransaksi.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // panelAccent2
            // 
            this.panelAccent2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.panelAccent2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccent2.Location = new System.Drawing.Point(0, 0);
            this.panelAccent2.Name = "panelAccent2";
            this.panelAccent2.Size = new System.Drawing.Size(214, 4);
            this.panelAccent2.TabIndex = 3;
            // 
            // lblSubTransaksi
            // 
            this.lblSubTransaksi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubTransaksi.AutoEllipsis = true;
            this.lblSubTransaksi.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubTransaksi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubTransaksi.Location = new System.Drawing.Point(14, 84);
            this.lblSubTransaksi.Name = "lblSubTransaksi";
            this.lblSubTransaksi.Size = new System.Drawing.Size(186, 22);
            this.lblSubTransaksi.TabIndex = 2;
            this.lblSubTransaksi.Text = "Struk selesai hari ini";
            // 
            // lblValTransaksi
            // 
            this.lblValTransaksi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblValTransaksi.AutoEllipsis = true;
            this.lblValTransaksi.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblValTransaksi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblValTransaksi.Location = new System.Drawing.Point(14, 42);
            this.lblValTransaksi.Name = "lblValTransaksi";
            this.lblValTransaksi.Size = new System.Drawing.Size(186, 38);
            this.lblValTransaksi.TabIndex = 1;
            this.lblValTransaksi.Text = "0 Nota";
            // 
            // lblTitleTransaksi
            // 
            this.lblTitleTransaksi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitleTransaksi.AutoEllipsis = true;
            this.lblTitleTransaksi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitleTransaksi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleTransaksi.Location = new System.Drawing.Point(14, 16);
            this.lblTitleTransaksi.Name = "lblTitleTransaksi";
            this.lblTitleTransaksi.Size = new System.Drawing.Size(186, 24);
            this.lblTitleTransaksi.TabIndex = 0;
            this.lblTitleTransaksi.Text = "Transaksi Hari Ini";
            // 
            // cardOmzet
            // 
            this.cardOmzet.BackColor = System.Drawing.Color.White;
            this.cardOmzet.Controls.Add(this.panelAccent1);
            this.cardOmzet.Controls.Add(this.lblSubOmzet);
            this.cardOmzet.Controls.Add(this.lblValOmzet);
            this.cardOmzet.Controls.Add(this.lblTitleOmzet);
            this.cardOmzet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOmzet.Location = new System.Drawing.Point(0, 4);
            this.cardOmzet.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.cardOmzet.Name = "cardOmzet";
            this.cardOmzet.Size = new System.Drawing.Size(222, 114);
            this.cardOmzet.TabIndex = 0;
            this.cardOmzet.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // panelAccent1
            // 
            this.panelAccent1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.panelAccent1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccent1.Location = new System.Drawing.Point(0, 0);
            this.panelAccent1.Name = "panelAccent1";
            this.panelAccent1.Size = new System.Drawing.Size(222, 4);
            this.panelAccent1.TabIndex = 3;
            // 
            // lblSubOmzet
            // 
            this.lblSubOmzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubOmzet.AutoEllipsis = true;
            this.lblSubOmzet.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubOmzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubOmzet.Location = new System.Drawing.Point(14, 84);
            this.lblSubOmzet.Name = "lblSubOmzet";
            this.lblSubOmzet.Size = new System.Drawing.Size(194, 22);
            this.lblSubOmzet.TabIndex = 2;
            this.lblSubOmzet.Text = "Akumulasi penjualan toko";
            // 
            // lblValOmzet
            // 
            this.lblValOmzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblValOmzet.AutoEllipsis = true;
            this.lblValOmzet.Font = new System.Drawing.Font("Segoe UI", 15.5F, System.Drawing.FontStyle.Bold);
            this.lblValOmzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblValOmzet.Location = new System.Drawing.Point(14, 42);
            this.lblValOmzet.Name = "lblValOmzet";
            this.lblValOmzet.Size = new System.Drawing.Size(194, 38);
            this.lblValOmzet.TabIndex = 1;
            this.lblValOmzet.Text = "Rp 0";
            // 
            // lblTitleOmzet
            // 
            this.lblTitleOmzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitleOmzet.AutoEllipsis = true;
            this.lblTitleOmzet.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTitleOmzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTitleOmzet.Location = new System.Drawing.Point(14, 16);
            this.lblTitleOmzet.Name = "lblTitleOmzet";
            this.lblTitleOmzet.Size = new System.Drawing.Size(194, 24);
            this.lblTitleOmzet.TabIndex = 0;
            this.lblTitleOmzet.Text = "Omzet Hari Ini";
            // 
            // panelBanner
            // 
            this.panelBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.panelBanner.Controls.Add(this.tlpBanner);
            this.panelBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBanner.Location = new System.Drawing.Point(0, 132);
            this.panelBanner.Name = "panelBanner";
            this.panelBanner.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelBanner.Size = new System.Drawing.Size(923, 86);
            this.panelBanner.TabIndex = 1;
            this.panelBanner.Paint += new System.Windows.Forms.PaintEventHandler(this.Banner_Paint);
            // 
            // tlpBanner
            // 
            this.tlpBanner.BackColor = System.Drawing.Color.Transparent;
            this.tlpBanner.ColumnCount = 2;
            this.tlpBanner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBanner.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpBanner.Controls.Add(this.panelBannerText, 0, 0);
            this.tlpBanner.Controls.Add(this.btnQuickKasir, 1, 0);
            this.tlpBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBanner.Location = new System.Drawing.Point(16, 12);
            this.tlpBanner.Name = "tlpBanner";
            this.tlpBanner.RowCount = 1;
            this.tlpBanner.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBanner.Size = new System.Drawing.Size(891, 62);
            this.tlpBanner.TabIndex = 0;
            // 
            // panelBannerText
            // 
            this.panelBannerText.Controls.Add(this.lblBannerSub);
            this.panelBannerText.Controls.Add(this.lblBannerTitle);
            this.panelBannerText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBannerText.Location = new System.Drawing.Point(0, 0);
            this.panelBannerText.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.panelBannerText.Name = "panelBannerText";
            this.panelBannerText.Size = new System.Drawing.Size(675, 62);
            this.panelBannerText.TabIndex = 0;
            // 
            // lblBannerSub
            // 
            this.lblBannerSub.AutoEllipsis = true;
            this.lblBannerSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBannerSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBannerSub.Location = new System.Drawing.Point(0, 30);
            this.lblBannerSub.Name = "lblBannerSub";
            this.lblBannerSub.Size = new System.Drawing.Size(675, 32);
            this.lblBannerSub.TabIndex = 1;
            this.lblBannerSub.Text = "Mulai transaksi baru dengan scan barcode atau pencarian produk cepat.";
            // 
            // lblBannerTitle
            // 
            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBannerTitle.Location = new System.Drawing.Point(0, 0);
            this.lblBannerTitle.Name = "lblBannerTitle";
            this.lblBannerTitle.Size = new System.Drawing.Size(271, 30);
            this.lblBannerTitle.TabIndex = 0;
            this.lblBannerTitle.Text = "Siap melayani pelanggan?";
            // 
            // btnQuickKasir
            // 
            this.btnQuickKasir.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnQuickKasir.Location = new System.Drawing.Point(691, 10);
            this.btnQuickKasir.Margin = new System.Windows.Forms.Padding(0);
            this.btnQuickKasir.Name = "btnQuickKasir";
            this.btnQuickKasir.Size = new System.Drawing.Size(200, 42);
            this.btnQuickKasir.TabIndex = 1;
            this.btnQuickKasir.Text = "Buka Kasir Sekarang â†’";
            this.btnQuickKasir.UseVisualStyleBackColor = true;
            this.btnQuickKasir.Click += new System.EventHandler(this.btnQuickKasir_Click);
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.72156F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.27844F));
            this.tlpBottom.Controls.Add(this.cardRecentTrx, 0, 0);
            this.tlpBottom.Controls.Add(this.cardLowStock, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(0, 218);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(923, 313);
            this.tlpBottom.TabIndex = 2;
            // 
            // cardRecentTrx
            // 
            this.cardRecentTrx.BackColor = System.Drawing.Color.White;
            this.cardRecentTrx.Controls.Add(this.dgvRecentTransactions);
            this.cardRecentTrx.Controls.Add(this.lblRecentTitle);
            this.cardRecentTrx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRecentTrx.Location = new System.Drawing.Point(0, 12);
            this.cardRecentTrx.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cardRecentTrx.Name = "cardRecentTrx";
            this.cardRecentTrx.Padding = new System.Windows.Forms.Padding(16);
            this.cardRecentTrx.Size = new System.Drawing.Size(534, 301);
            this.cardRecentTrx.TabIndex = 0;
            this.cardRecentTrx.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // dgvRecentTransactions
            // 
            this.dgvRecentTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTrxInvoice,
            this.colTrxTime,
            this.colTrxCashier,
            this.colTrxMethod,
            this.colTrxTotal});
            this.dgvRecentTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentTransactions.Location = new System.Drawing.Point(16, 52);
            this.dgvRecentTransactions.Name = "dgvRecentTransactions";
            this.dgvRecentTransactions.ReadOnly = true;
            this.dgvRecentTransactions.RowHeadersWidth = 62;
            this.dgvRecentTransactions.RowTemplate.Height = 28;
            this.dgvRecentTransactions.Size = new System.Drawing.Size(502, 233);
            this.dgvRecentTransactions.TabIndex = 1;
            // 
            // colTrxInvoice
            // 
            this.colTrxInvoice.FillWeight = 125F;
            this.colTrxInvoice.HeaderText = "No. Faktur";
            this.colTrxInvoice.MinimumWidth = 8;
            this.colTrxInvoice.Name = "colTrxInvoice";
            this.colTrxInvoice.ReadOnly = true;
            this.colTrxInvoice.Width = 150;
            // 
            // colTrxTime
            // 
            this.colTrxTime.FillWeight = 90F;
            this.colTrxTime.HeaderText = "Waktu";
            this.colTrxTime.MinimumWidth = 8;
            this.colTrxTime.Name = "colTrxTime";
            this.colTrxTime.ReadOnly = true;
            this.colTrxTime.Width = 150;
            // 
            // colTrxCashier
            // 
            this.colTrxCashier.FillWeight = 115F;
            this.colTrxCashier.HeaderText = "Kasir";
            this.colTrxCashier.MinimumWidth = 8;
            this.colTrxCashier.Name = "colTrxCashier";
            this.colTrxCashier.ReadOnly = true;
            this.colTrxCashier.Width = 150;
            // 
            // colTrxMethod
            // 
            this.colTrxMethod.FillWeight = 70F;
            this.colTrxMethod.HeaderText = "Metode";
            this.colTrxMethod.MinimumWidth = 8;
            this.colTrxMethod.Name = "colTrxMethod";
            this.colTrxMethod.ReadOnly = true;
            this.colTrxMethod.Width = 150;
            // 
            // colTrxTotal
            // 
            this.colTrxTotal.FillWeight = 95F;
            this.colTrxTotal.HeaderText = "Total";
            this.colTrxTotal.MinimumWidth = 8;
            this.colTrxTotal.Name = "colTrxTotal";
            this.colTrxTotal.ReadOnly = true;
            this.colTrxTotal.Width = 150;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblRecentTitle.Location = new System.Drawing.Point(16, 16);
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.Size = new System.Drawing.Size(502, 36);
            this.lblRecentTitle.TabIndex = 0;
            this.lblRecentTitle.Text = "Transaksi Terbaru";
            // 
            // cardLowStock
            // 
            this.cardLowStock.BackColor = System.Drawing.Color.White;
            this.cardLowStock.Controls.Add(this.dgvLowStock);
            this.cardLowStock.Controls.Add(this.lblLowStockTitle);
            this.cardLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLowStock.Location = new System.Drawing.Point(550, 12);
            this.cardLowStock.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.cardLowStock.Name = "cardLowStock";
            this.cardLowStock.Padding = new System.Windows.Forms.Padding(16);
            this.cardLowStock.Size = new System.Drawing.Size(373, 301);
            this.cardLowStock.TabIndex = 1;
            this.cardLowStock.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // dgvLowStock
            // 
            this.dgvLowStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLowStock.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLowCode,
            this.colLowName,
            this.colLowStock,
            this.colLowUnit});
            this.dgvLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLowStock.Location = new System.Drawing.Point(16, 52);
            this.dgvLowStock.Name = "dgvLowStock";
            this.dgvLowStock.ReadOnly = true;
            this.dgvLowStock.RowHeadersWidth = 62;
            this.dgvLowStock.RowTemplate.Height = 28;
            this.dgvLowStock.Size = new System.Drawing.Size(341, 233);
            this.dgvLowStock.TabIndex = 1;
            // 
            // colLowCode
            // 
            this.colLowCode.FillWeight = 75F;
            this.colLowCode.HeaderText = "Kode";
            this.colLowCode.MinimumWidth = 8;
            this.colLowCode.Name = "colLowCode";
            this.colLowCode.ReadOnly = true;
            this.colLowCode.Width = 150;
            // 
            // colLowName
            // 
            this.colLowName.FillWeight = 160F;
            this.colLowName.HeaderText = "Nama Produk";
            this.colLowName.MinimumWidth = 8;
            this.colLowName.Name = "colLowName";
            this.colLowName.ReadOnly = true;
            this.colLowName.Width = 150;
            // 
            // colLowStock
            // 
            this.colLowStock.FillWeight = 55F;
            this.colLowStock.HeaderText = "Stok";
            this.colLowStock.MinimumWidth = 8;
            this.colLowStock.Name = "colLowStock";
            this.colLowStock.ReadOnly = true;
            this.colLowStock.Width = 150;
            // 
            // colLowUnit
            // 
            this.colLowUnit.FillWeight = 65F;
            this.colLowUnit.HeaderText = "Satuan";
            this.colLowUnit.MinimumWidth = 8;
            this.colLowUnit.Name = "colLowUnit";
            this.colLowUnit.ReadOnly = true;
            this.colLowUnit.Width = 150;
            // 
            // lblLowStockTitle
            // 
            this.lblLowStockTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLowStockTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblLowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblLowStockTitle.Location = new System.Drawing.Point(16, 16);
            this.lblLowStockTitle.Name = "lblLowStockTitle";
            this.lblLowStockTitle.Size = new System.Drawing.Size(341, 36);
            this.lblLowStockTitle.TabIndex = 0;
            this.lblLowStockTitle.Text = "Peringatan Stok Menipis";
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 531);
            this.Controls.Add(this.tlpBottom);
            this.Controls.Add(this.panelBanner);
            this.Controls.Add(this.tlpKpi);
            this.Name = "FormDashboard";
            this.Text = "Dashboard";
            this.tlpKpi.ResumeLayout(false);
            this.cardStokTipis.ResumeLayout(false);
            this.cardProduk.ResumeLayout(false);
            this.cardTransaksi.ResumeLayout(false);
            this.cardOmzet.ResumeLayout(false);
            this.panelBanner.ResumeLayout(false);
            this.tlpBanner.ResumeLayout(false);
            this.panelBannerText.ResumeLayout(false);
            this.panelBannerText.PerformLayout();
            this.tlpBottom.ResumeLayout(false);
            this.cardRecentTrx.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).EndInit();
            this.cardLowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLowStock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private System.Windows.Forms.Panel cardOmzet;
        private System.Windows.Forms.Panel panelAccent1;
        private System.Windows.Forms.Label lblTitleOmzet;
        private System.Windows.Forms.Label lblValOmzet;
        private System.Windows.Forms.Label lblSubOmzet;
        private System.Windows.Forms.Panel cardTransaksi;
        private System.Windows.Forms.Panel panelAccent2;
        private System.Windows.Forms.Label lblTitleTransaksi;
        private System.Windows.Forms.Label lblValTransaksi;
        private System.Windows.Forms.Label lblSubTransaksi;
        private System.Windows.Forms.Panel cardProduk;
        private System.Windows.Forms.Panel panelAccent3;
        private System.Windows.Forms.Label lblTitleProduk;
        private System.Windows.Forms.Label lblValProduk;
        private System.Windows.Forms.Label lblSubProduk;
        private System.Windows.Forms.Panel cardStokTipis;
        private System.Windows.Forms.Panel panelAccent4;
        private System.Windows.Forms.Label lblTitleStokTipis;
        private System.Windows.Forms.Label lblValStokTipis;
        private System.Windows.Forms.Label lblSubStokTipis;
        private System.Windows.Forms.Panel panelBanner;
        private System.Windows.Forms.TableLayoutPanel tlpBanner;
        private System.Windows.Forms.Panel panelBannerText;
        private System.Windows.Forms.Label lblBannerTitle;
        private System.Windows.Forms.Label lblBannerSub;
        private System.Windows.Forms.Button btnQuickKasir;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Panel cardRecentTrx;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.DataGridView dgvRecentTransactions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrxInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrxTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrxCashier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrxMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrxTotal;
        private System.Windows.Forms.Panel cardLowStock;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLowCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLowName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLowStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLowUnit;
    }
}
