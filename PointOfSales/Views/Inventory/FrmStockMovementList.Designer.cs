namespace PointOfSales.Views.Inventory
{
    partial class FrmStockMovementList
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelGridCard = new System.Windows.Forms.Panel();
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuyPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockAfter = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRefInvoice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStaff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNotes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSpacer2 = new System.Windows.Forms.Panel();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.tlpToolbar = new System.Windows.Forms.TableLayoutPanel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRecordMovement = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblNote = new System.Windows.Forms.Label();
            this.panelSpacer1 = new System.Windows.Forms.Panel();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.flpFilter = new System.Windows.Forms.FlowLayoutPanel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnShow = new System.Windows.Forms.Button();
            this.panelStatusBar = new System.Windows.Forms.Panel();
            this.tlpStatus = new System.Windows.Forms.TableLayoutPanel();
            this.lblCurrentStock = new System.Windows.Forms.Label();
            this.lblTotalMovements = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.panelToolbar.SuspendLayout();
            this.tlpToolbar.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.flpFilter.SuspendLayout();
            this.panelStatusBar.SuspendLayout();
            this.tlpStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblHeaderSub);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            this.panelHeader.Size = new System.Drawing.Size(1080, 68);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.Header_Paint);
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoEllipsis = true;
            this.lblHeaderSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblHeaderSub.Location = new System.Drawing.Point(20, 48);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(1040, 8);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "Pantau riwayat barang masuk, keluar dari kasir, dan penyesuaian stok (koreksi).";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(426, 36);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Kartu Stok & Riwayat Mutasi Produk";
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelGridCard);
            this.panelBody.Controls.Add(this.panelSpacer2);
            this.panelBody.Controls.Add(this.panelToolbar);
            this.panelBody.Controls.Add(this.panelSpacer1);
            this.panelBody.Controls.Add(this.panelFilter);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 68);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.panelBody.Size = new System.Drawing.Size(1080, 514);
            this.panelBody.TabIndex = 1;
            // 
            // panelGridCard
            // 
            this.panelGridCard.Controls.Add(this.dgvMovements);
            this.panelGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGridCard.Location = new System.Drawing.Point(20, 153);
            this.panelGridCard.Name = "panelGridCard";
            this.panelGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.panelGridCard.Size = new System.Drawing.Size(1040, 345);
            this.panelGridCard.TabIndex = 4;
            this.panelGridCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // dgvMovements
            // 
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDate,
            this.colType,
            this.colQty,
            this.colBuyPrice,
            this.colStockAfter,
            this.colRefInvoice,
            this.colStaff,
            this.colNotes});
            this.dgvMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovements.Location = new System.Drawing.Point(12, 12);
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.ReadOnly = true;
            this.dgvMovements.RowHeadersWidth = 62;
            this.dgvMovements.Size = new System.Drawing.Size(1016, 321);
            this.dgvMovements.TabIndex = 0;
            // 
            // colDate
            // 
            this.colDate.HeaderText = "Tanggal";
            this.colDate.MinimumWidth = 8;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            this.colDate.Width = 150;
            // 
            // colType
            // 
            this.colType.FillWeight = 65F;
            this.colType.HeaderText = "Jenis";
            this.colType.MinimumWidth = 8;
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.Width = 150;
            // 
            // colQty
            // 
            this.colQty.FillWeight = 50F;
            this.colQty.HeaderText = "Qty";
            this.colQty.MinimumWidth = 8;
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            this.colQty.Width = 150;
            // 
            // colBuyPrice
            // 
            this.colBuyPrice.FillWeight = 70F;
            this.colBuyPrice.HeaderText = "H. Beli";
            this.colBuyPrice.MinimumWidth = 8;
            this.colBuyPrice.Name = "colBuyPrice";
            this.colBuyPrice.ReadOnly = true;
            this.colBuyPrice.Width = 150;
            // 
            // colStockAfter
            // 
            this.colStockAfter.FillWeight = 85F;
            this.colStockAfter.HeaderText = "Stok Sesudah";
            this.colStockAfter.MinimumWidth = 8;
            this.colStockAfter.Name = "colStockAfter";
            this.colStockAfter.ReadOnly = true;
            this.colStockAfter.Width = 150;
            // 
            // colRefInvoice
            // 
            this.colRefInvoice.FillWeight = 90F;
            this.colRefInvoice.HeaderText = "Ref. Invoice";
            this.colRefInvoice.MinimumWidth = 8;
            this.colRefInvoice.Name = "colRefInvoice";
            this.colRefInvoice.ReadOnly = true;
            this.colRefInvoice.Width = 150;
            // 
            // colStaff
            // 
            this.colStaff.FillWeight = 65F;
            this.colStaff.HeaderText = "Petugas";
            this.colStaff.MinimumWidth = 8;
            this.colStaff.Name = "colStaff";
            this.colStaff.ReadOnly = true;
            this.colStaff.Width = 150;
            // 
            // colNotes
            // 
            this.colNotes.FillWeight = 140F;
            this.colNotes.HeaderText = "Keterangan";
            this.colNotes.MinimumWidth = 8;
            this.colNotes.Name = "colNotes";
            this.colNotes.ReadOnly = true;
            this.colNotes.Width = 150;
            // 
            // panelSpacer2
            // 
            this.panelSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSpacer2.Location = new System.Drawing.Point(20, 141);
            this.panelSpacer2.Name = "panelSpacer2";
            this.panelSpacer2.Size = new System.Drawing.Size(1040, 12);
            this.panelSpacer2.TabIndex = 3;
            // 
            // panelToolbar
            // 
            this.panelToolbar.AutoSize = true;
            this.panelToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelToolbar.Controls.Add(this.tlpToolbar);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(20, 85);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.panelToolbar.Size = new System.Drawing.Size(1040, 56);
            this.panelToolbar.TabIndex = 2;
            this.panelToolbar.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // tlpToolbar
            // 
            this.tlpToolbar.AutoSize = true;
            this.tlpToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpToolbar.ColumnCount = 2;
            this.tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpToolbar.Controls.Add(this.flpActions, 0, 0);
            this.tlpToolbar.Controls.Add(this.lblNote, 1, 0);
            this.tlpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpToolbar.Location = new System.Drawing.Point(12, 10);
            this.tlpToolbar.Name = "tlpToolbar";
            this.tlpToolbar.RowCount = 1;
            this.tlpToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpToolbar.Size = new System.Drawing.Size(1016, 36);
            this.tlpToolbar.TabIndex = 0;
            // 
            // flpActions
            // 
            this.flpActions.AutoSize = true;
            this.flpActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpActions.Controls.Add(this.btnRecordMovement);
            this.flpActions.Controls.Add(this.btnRefresh);
            this.flpActions.Location = new System.Drawing.Point(0, 0);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(216, 72);
            this.flpActions.TabIndex = 0;
            // 
            // btnRecordMovement
            // 
            this.btnRecordMovement.Location = new System.Drawing.Point(0, 0);
            this.btnRecordMovement.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRecordMovement.Name = "btnRecordMovement";
            this.btnRecordMovement.Size = new System.Drawing.Size(208, 36);
            this.btnRecordMovement.TabIndex = 0;
            this.btnRecordMovement.Text = "+ Catat Masuk / Koreksi";
            this.btnRecordMovement.Click += new System.EventHandler(this.btnRecordMovement_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(0, 36);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 36);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblNote
            // 
            this.lblNote.AutoEllipsis = true;
            this.lblNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.Location = new System.Drawing.Point(228, 0);
            this.lblNote.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(788, 72);
            this.lblNote.TabIndex = 1;
            this.lblNote.Text = "*Mutasi Keluar tercipta otomatis dari transaksi penjualan";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelSpacer1
            // 
            this.panelSpacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSpacer1.Location = new System.Drawing.Point(20, 75);
            this.panelSpacer1.Name = "panelSpacer1";
            this.panelSpacer1.Size = new System.Drawing.Size(1040, 10);
            this.panelSpacer1.TabIndex = 1;
            // 
            // panelFilter
            // 
            this.panelFilter.AutoSize = true;
            this.panelFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelFilter.Controls.Add(this.flpFilter);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(20, 16);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.panelFilter.Size = new System.Drawing.Size(1040, 59);
            this.panelFilter.TabIndex = 0;
            this.panelFilter.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // flpFilter
            // 
            this.flpFilter.AutoSize = true;
            this.flpFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpFilter.Controls.Add(this.lblProduct);
            this.flpFilter.Controls.Add(this.cmbProduct);
            this.flpFilter.Controls.Add(this.lblType);
            this.flpFilter.Controls.Add(this.cmbType);
            this.flpFilter.Controls.Add(this.lblPeriod);
            this.flpFilter.Controls.Add(this.dtpFrom);
            this.flpFilter.Controls.Add(this.lblTo);
            this.flpFilter.Controls.Add(this.dtpTo);
            this.flpFilter.Controls.Add(this.btnShow);
            this.flpFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFilter.Location = new System.Drawing.Point(12, 10);
            this.flpFilter.Name = "flpFilter";
            this.flpFilter.Size = new System.Drawing.Size(1016, 39);
            this.flpFilter.TabIndex = 0;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Location = new System.Drawing.Point(0, 7);
            this.lblProduct.Margin = new System.Windows.Forms.Padding(0, 7, 6, 4);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(73, 25);
            this.lblProduct.TabIndex = 0;
            this.lblProduct.Text = "Produk:";
            // 
            // cmbProduct
            // 
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Location = new System.Drawing.Point(79, 3);
            this.cmbProduct.Margin = new System.Windows.Forms.Padding(0, 3, 14, 4);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(220, 33);
            this.cmbProduct.TabIndex = 1;
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(313, 7);
            this.lblType.Margin = new System.Windows.Forms.Padding(0, 7, 6, 4);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(53, 25);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Jenis:";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "Semua",
            "Masuk",
            "Keluar",
            "Koreksi"});
            this.cmbType.Location = new System.Drawing.Point(372, 3);
            this.cmbType.Margin = new System.Windows.Forms.Padding(0, 3, 14, 4);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(114, 33);
            this.cmbType.TabIndex = 3;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged);
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Location = new System.Drawing.Point(500, 7);
            this.lblPeriod.Margin = new System.Windows.Forms.Padding(0, 7, 6, 4);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(75, 25);
            this.lblPeriod.TabIndex = 4;
            this.lblPeriod.Text = "Periode:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(581, 4);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 4, 8, 4);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(124, 31);
            this.dtpFrom.TabIndex = 5;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(713, 7);
            this.lblTo.Margin = new System.Windows.Forms.Padding(0, 7, 8, 4);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(38, 25);
            this.lblTo.TabIndex = 6;
            this.lblTo.Text = "s/d";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(759, 4);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 4, 14, 4);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(124, 31);
            this.dtpTo.TabIndex = 7;
            // 
            // btnShow
            // 
            this.btnShow.Location = new System.Drawing.Point(897, 0);
            this.btnShow.Margin = new System.Windows.Forms.Padding(0);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(110, 34);
            this.btnShow.TabIndex = 8;
            this.btnShow.Text = "Tampilkan";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // panelStatusBar
            // 
            this.panelStatusBar.Controls.Add(this.tlpStatus);
            this.panelStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatusBar.Location = new System.Drawing.Point(0, 582);
            this.panelStatusBar.Name = "panelStatusBar";
            this.panelStatusBar.Padding = new System.Windows.Forms.Padding(20, 6, 20, 6);
            this.panelStatusBar.Size = new System.Drawing.Size(1080, 38);
            this.panelStatusBar.TabIndex = 2;
            this.panelStatusBar.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // tlpStatus
            // 
            this.tlpStatus.ColumnCount = 2;
            this.tlpStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStatus.Controls.Add(this.lblCurrentStock, 0, 0);
            this.tlpStatus.Controls.Add(this.lblTotalMovements, 1, 0);
            this.tlpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStatus.Location = new System.Drawing.Point(20, 6);
            this.tlpStatus.Name = "tlpStatus";
            this.tlpStatus.RowCount = 1;
            this.tlpStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStatus.Size = new System.Drawing.Size(1040, 26);
            this.tlpStatus.TabIndex = 0;
            // 
            // lblCurrentStock
            // 
            this.lblCurrentStock.AutoEllipsis = true;
            this.lblCurrentStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentStock.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStock.Location = new System.Drawing.Point(0, 0);
            this.lblCurrentStock.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentStock.Name = "lblCurrentStock";
            this.lblCurrentStock.Size = new System.Drawing.Size(520, 26);
            this.lblCurrentStock.TabIndex = 0;
            this.lblCurrentStock.Text = "Stok Produk Saat Ini: 0 pcs";
            this.lblCurrentStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalMovements
            // 
            this.lblTotalMovements.AutoEllipsis = true;
            this.lblTotalMovements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalMovements.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblTotalMovements.Location = new System.Drawing.Point(520, 0);
            this.lblTotalMovements.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalMovements.Name = "lblTotalMovements";
            this.lblTotalMovements.Size = new System.Drawing.Size(520, 26);
            this.lblTotalMovements.TabIndex = 1;
            this.lblTotalMovements.Text = "Total Riwayat Ditampilkan: 0 mutasi";
            this.lblTotalMovements.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmStockMovementList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 620);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelStatusBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(860, 500);
            this.Name = "FrmStockMovementList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kartu Stok & Riwayat Mutasi Produk â€” FrmStockMovementList";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.tlpToolbar.ResumeLayout(false);
            this.tlpToolbar.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.flpFilter.ResumeLayout(false);
            this.flpFilter.PerformLayout();
            this.panelStatusBar.ResumeLayout(false);
            this.tlpStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.FlowLayoutPanel flpFilter;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Panel panelSpacer1;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.TableLayoutPanel tlpToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnRecordMovement;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Panel panelSpacer2;
        private System.Windows.Forms.Panel panelGridCard;
        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuyPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockAfter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRefInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStaff;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNotes;
        private System.Windows.Forms.Panel panelStatusBar;
        private System.Windows.Forms.TableLayoutPanel tlpStatus;
        private System.Windows.Forms.Label lblCurrentStock;
        private System.Windows.Forms.Label lblTotalMovements;
    }
}
