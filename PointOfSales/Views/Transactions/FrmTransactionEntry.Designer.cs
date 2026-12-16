namespace PointOfSales.Views.Transactions
{
    partial class FrmTransactionEntry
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
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblInvoiceNo = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblCashier = new System.Windows.Forms.Label();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelCartCard = new System.Windows.Forms.Panel();
            this.dgvCartItems = new System.Windows.Forms.DataGridView();
            this.colSku = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSellPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotalItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.flpCartActions = new System.Windows.Forms.FlowLayoutPanel();
            this.lblScan = new System.Windows.Forms.Label();
            this.txtScanBarcode = new System.Windows.Forms.TextBox();
            this.btnScanAdd = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnEditQty = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.panelPaymentCard = new System.Windows.Forms.Panel();
            this.lblQrisNote = new System.Windows.Forms.Label();
            this.btnShowQris = new System.Windows.Forms.Button();
            this.rbTransfer = new System.Windows.Forms.RadioButton();
            this.rbQris = new System.Windows.Forms.RadioButton();
            this.rbCash = new System.Windows.Forms.RadioButton();
            this.lblPaymentTitle = new System.Windows.Forms.Label();
            this.panelSummaryCard = new System.Windows.Forms.Panel();
            this.tlpSummary = new System.Windows.Forms.TableLayoutPanel();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.numCashReceived = new System.Windows.Forms.NumericUpDown();
            this.lblCashReceived = new System.Windows.Forms.Label();
            this.txtTotalPay = new System.Windows.Forms.TextBox();
            this.lblTotalPay = new System.Windows.Forms.Label();
            this.numDiscount = new System.Windows.Forms.NumericUpDown();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSaveAndPrint = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.panelCartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartItems)).BeginInit();
            this.flpCartActions.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.panelPaymentCard.SuspendLayout();
            this.panelSummaryCard.SuspendLayout();
            this.tlpSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCashReceived)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscount)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.flpFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.tlpHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelHeader.Size = new System.Drawing.Size(980, 48);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 3;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpHeader.Controls.Add(this.lblInvoiceNo, 0, 0);
            this.tlpHeader.Controls.Add(this.lblDate, 1, 0);
            this.tlpHeader.Controls.Add(this.lblCashier, 2, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(20, 10);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(940, 28);
            this.tlpHeader.TabIndex = 0;
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoEllipsis = true;
            this.lblInvoiceNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoiceNo.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNo.Margin = new System.Windows.Forms.Padding(0);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Text = "No Invoice: -";
            this.lblInvoiceNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDate
            // 
            this.lblDate.AutoEllipsis = true;
            this.lblDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDate.Margin = new System.Windows.Forms.Padding(0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "Tanggal: -";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCashier
            // 
            this.lblCashier.AutoEllipsis = true;
            this.lblCashier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCashier.Margin = new System.Windows.Forms.Padding(0);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Text = "Kasir: -";
            this.lblCashier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.panelCartCard, 0, 0);
            this.tlpMain.Controls.Add(this.tlpBottom, 0, 1);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 48);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.tlpMain.RowCount = 2;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 250F));
            this.tlpMain.Size = new System.Drawing.Size(980, 520);
            this.tlpMain.TabIndex = 1;
            // 
            // panelCartCard
            // 
            this.panelCartCard.Controls.Add(this.dgvCartItems);
            this.panelCartCard.Controls.Add(this.flpCartActions);
            this.panelCartCard.Controls.Add(this.lblCartTitle);
            this.panelCartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCartCard.Location = new System.Drawing.Point(20, 16);
            this.panelCartCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.panelCartCard.Name = "panelCartCard";
            this.panelCartCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelCartCard.Size = new System.Drawing.Size(940, 226);
            this.panelCartCard.TabIndex = 0;
            this.panelCartCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCartTitle.Location = new System.Drawing.Point(16, 16);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(908, 28);
            this.lblCartTitle.TabIndex = 0;
            this.lblCartTitle.Text = "Daftar Item Belanja (transaction_details)";
            // 
            // flpCartActions
            // 
            this.flpCartActions.AutoSize = true;
            this.flpCartActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpCartActions.Controls.Add(this.lblScan);
            this.flpCartActions.Controls.Add(this.txtScanBarcode);
            this.flpCartActions.Controls.Add(this.btnScanAdd);
            this.flpCartActions.Controls.Add(this.btnAddItem);
            this.flpCartActions.Controls.Add(this.btnEditQty);
            this.flpCartActions.Controls.Add(this.btnRemoveItem);
            this.flpCartActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpCartActions.Location = new System.Drawing.Point(16, 44);
            this.flpCartActions.Name = "flpCartActions";
            this.flpCartActions.Padding = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this.flpCartActions.Size = new System.Drawing.Size(908, 48);
            this.flpCartActions.TabIndex = 1;
            // 
            // lblScan
            // 
            this.lblScan.AutoSize = true;
            this.lblScan.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblScan.Location = new System.Drawing.Point(0, 7);
            this.lblScan.Margin = new System.Windows.Forms.Padding(0, 7, 6, 0);
            this.lblScan.Name = "lblScan";
            this.lblScan.Size = new System.Drawing.Size(96, 20);
            this.lblScan.TabIndex = 0;
            this.lblScan.Text = "Scan Barcode:";
            // 
            // txtScanBarcode
            // 
            this.txtScanBarcode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtScanBarcode.Location = new System.Drawing.Point(102, 3);
            this.txtScanBarcode.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this.txtScanBarcode.Name = "txtScanBarcode";
            this.txtScanBarcode.Size = new System.Drawing.Size(210, 29);
            this.txtScanBarcode.TabIndex = 1;
            this.txtScanBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtScanBarcode_KeyDown);
            // 
            // btnScanAdd
            // 
            this.btnScanAdd.Location = new System.Drawing.Point(318, 0);
            this.btnScanAdd.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.btnScanAdd.Name = "btnScanAdd";
            this.btnScanAdd.Size = new System.Drawing.Size(112, 34);
            this.btnScanAdd.TabIndex = 2;
            this.btnScanAdd.Text = "Scan / Cari";
            this.btnScanAdd.Click += new System.EventHandler(this.btnScanAdd_Click);
            // 
            // btnAddItem
            // 
            this.btnAddItem.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(142, 34);
            this.btnAddItem.TabIndex = 0;
            this.btnAddItem.Text = "+ Tambah Item";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnEditQty
            // 
            this.btnEditQty.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEditQty.Name = "btnEditQty";
            this.btnEditQty.Size = new System.Drawing.Size(110, 34);
            this.btnEditQty.TabIndex = 1;
            this.btnEditQty.Text = "Ubah Qty";
            this.btnEditQty.Click += new System.EventHandler(this.btnEditQty_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Margin = new System.Windows.Forms.Padding(0);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(116, 34);
            this.btnRemoveItem.TabIndex = 2;
            this.btnRemoveItem.Text = "Hapus Item";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // dgvCartItems
            // 
            this.dgvCartItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCartItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSku,
            this.colProductName,
            this.colSellPrice,
            this.colQty,
            this.colSubtotalItem});
            this.dgvCartItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCartItems.Location = new System.Drawing.Point(16, 92);
            this.dgvCartItems.Name = "dgvCartItems";
            this.dgvCartItems.ReadOnly = true;
            this.dgvCartItems.Size = new System.Drawing.Size(908, 118);
            this.dgvCartItems.TabIndex = 2;
            // 
            // colSku
            // 
            this.colSku.FillWeight = 80F;
            this.colSku.HeaderText = "SKU";
            this.colSku.Name = "colSku";
            this.colSku.ReadOnly = true;
            // 
            // colProductName
            // 
            this.colProductName.FillWeight = 185F;
            this.colProductName.HeaderText = "Nama Produk";
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            // 
            // colSellPrice
            // 
            this.colSellPrice.FillWeight = 90F;
            this.colSellPrice.HeaderText = "Harga Jual";
            this.colSellPrice.Name = "colSellPrice";
            this.colSellPrice.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.FillWeight = 55F;
            this.colQty.HeaderText = "Qty";
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            // 
            // colSubtotalItem
            // 
            this.colSubtotalItem.FillWeight = 95F;
            this.colSubtotalItem.HeaderText = "Subtotal Item";
            this.colSubtotalItem.Name = "colSubtotalItem";
            this.colSubtotalItem.ReadOnly = true;
            // 
            // tlpBottom
            // 
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBottom.Controls.Add(this.panelPaymentCard, 0, 0);
            this.tlpBottom.Controls.Add(this.panelSummaryCard, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBottom.Location = new System.Drawing.Point(20, 254);
            this.tlpBottom.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(940, 250);
            this.tlpBottom.TabIndex = 1;
            // 
            // panelPaymentCard
            // 
            this.panelPaymentCard.Controls.Add(this.lblQrisNote);
            this.panelPaymentCard.Controls.Add(this.btnShowQris);
            this.panelPaymentCard.Controls.Add(this.rbTransfer);
            this.panelPaymentCard.Controls.Add(this.rbQris);
            this.panelPaymentCard.Controls.Add(this.rbCash);
            this.panelPaymentCard.Controls.Add(this.lblPaymentTitle);
            this.panelPaymentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPaymentCard.Location = new System.Drawing.Point(0, 0);
            this.panelPaymentCard.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelPaymentCard.Name = "panelPaymentCard";
            this.panelPaymentCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelPaymentCard.Size = new System.Drawing.Size(462, 250);
            this.panelPaymentCard.TabIndex = 0;
            this.panelPaymentCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // lblPaymentTitle
            // 
            this.lblPaymentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPaymentTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblPaymentTitle.Location = new System.Drawing.Point(16, 16);
            this.lblPaymentTitle.Name = "lblPaymentTitle";
            this.lblPaymentTitle.Size = new System.Drawing.Size(430, 28);
            this.lblPaymentTitle.TabIndex = 0;
            this.lblPaymentTitle.Text = "Metode Pembayaran";
            // 
            // rbCash
            // 
            this.rbCash.AutoSize = true;
            this.rbCash.Checked = true;
            this.rbCash.Location = new System.Drawing.Point(16, 52);
            this.rbCash.Name = "rbCash";
            this.rbCash.Size = new System.Drawing.Size(66, 24);
            this.rbCash.TabIndex = 1;
            this.rbCash.TabStop = true;
            this.rbCash.Text = "Tunai";
            this.rbCash.UseVisualStyleBackColor = true;
            this.rbCash.CheckedChanged += new System.EventHandler(this.rbPaymentMethod_CheckedChanged);
            // 
            // rbQris
            // 
            this.rbQris.AutoSize = true;
            this.rbQris.Location = new System.Drawing.Point(16, 82);
            this.rbQris.Name = "rbQris";
            this.rbQris.Size = new System.Drawing.Size(112, 24);
            this.rbQris.TabIndex = 2;
            this.rbQris.Text = "QRIS (Statis)";
            this.rbQris.UseVisualStyleBackColor = true;
            this.rbQris.CheckedChanged += new System.EventHandler(this.rbPaymentMethod_CheckedChanged);
            // 
            // rbTransfer
            // 
            this.rbTransfer.AutoSize = true;
            this.rbTransfer.Location = new System.Drawing.Point(16, 112);
            this.rbTransfer.Name = "rbTransfer";
            this.rbTransfer.Size = new System.Drawing.Size(84, 24);
            this.rbTransfer.TabIndex = 3;
            this.rbTransfer.Text = "Transfer";
            this.rbTransfer.UseVisualStyleBackColor = true;
            this.rbTransfer.CheckedChanged += new System.EventHandler(this.rbPaymentMethod_CheckedChanged);
            // 
            // btnShowQris
            // 
            this.btnShowQris.Location = new System.Drawing.Point(16, 146);
            this.btnShowQris.Name = "btnShowQris";
            this.btnShowQris.Size = new System.Drawing.Size(188, 36);
            this.btnShowQris.TabIndex = 4;
            this.btnShowQris.Text = "Tampilkan QRIS Toko";
            this.btnShowQris.Click += new System.EventHandler(this.btnShowQris_Click);
            // 
            // lblQrisNote
            // 
            this.lblQrisNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQrisNote.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblQrisNote.Location = new System.Drawing.Point(16, 194);
            this.lblQrisNote.Name = "lblQrisNote";
            this.lblQrisNote.Size = new System.Drawing.Size(430, 38);
            this.lblQrisNote.TabIndex = 5;
            this.lblQrisNote.Text = "*Konfirmasi manual oleh kasir saat pelanggan selesai memindai QRIS statis.";
            // 
            // panelSummaryCard
            // 
            this.panelSummaryCard.Controls.Add(this.tlpSummary);
            this.panelSummaryCard.Controls.Add(this.lblSummaryTitle);
            this.panelSummaryCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSummaryCard.Location = new System.Drawing.Point(478, 0);
            this.panelSummaryCard.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelSummaryCard.Name = "panelSummaryCard";
            this.panelSummaryCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelSummaryCard.Size = new System.Drawing.Size(462, 250);
            this.panelSummaryCard.TabIndex = 1;
            this.panelSummaryCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.Location = new System.Drawing.Point(16, 16);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(430, 28);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Ringkasan Pembayaran";
            // 
            // tlpSummary
            // 
            this.tlpSummary.ColumnCount = 2;
            this.tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.tlpSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSummary.Controls.Add(this.lblSubtotal, 0, 0);
            this.tlpSummary.Controls.Add(this.txtSubtotal, 1, 0);
            this.tlpSummary.Controls.Add(this.lblDiscount, 0, 1);
            this.tlpSummary.Controls.Add(this.numDiscount, 1, 1);
            this.tlpSummary.Controls.Add(this.lblTotalPay, 0, 2);
            this.tlpSummary.Controls.Add(this.txtTotalPay, 1, 2);
            this.tlpSummary.Controls.Add(this.lblCashReceived, 0, 3);
            this.tlpSummary.Controls.Add(this.numCashReceived, 1, 3);
            this.tlpSummary.Controls.Add(this.lblChange, 0, 4);
            this.tlpSummary.Controls.Add(this.txtChange, 1, 4);
            this.tlpSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSummary.Location = new System.Drawing.Point(16, 44);
            this.tlpSummary.Name = "tlpSummary";
            this.tlpSummary.RowCount = 5;
            this.tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpSummary.Size = new System.Drawing.Size(430, 190);
            this.tlpSummary.TabIndex = 1;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "Subtotal";
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(290, 26);
            this.txtSubtotal.TabIndex = 0;
            this.txtSubtotal.Text = "Rp 0";
            // 
            // lblDiscount
            // 
            this.lblDiscount.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Text = "Diskon";
            // 
            // numDiscount
            // 
            this.numDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numDiscount.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numDiscount.Name = "numDiscount";
            this.numDiscount.Size = new System.Drawing.Size(290, 26);
            this.numDiscount.TabIndex = 1;
            this.numDiscount.ThousandsSeparator = true;
            this.numDiscount.ValueChanged += new System.EventHandler(this.numDiscount_ValueChanged);
            // 
            // lblTotalPay
            // 
            this.lblTotalPay.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTotalPay.AutoSize = true;
            this.lblTotalPay.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalPay.Name = "lblTotalPay";
            this.lblTotalPay.Text = "Total Bayar";
            // 
            // txtTotalPay
            // 
            this.txtTotalPay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalPay.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtTotalPay.Name = "txtTotalPay";
            this.txtTotalPay.ReadOnly = true;
            this.txtTotalPay.Size = new System.Drawing.Size(290, 26);
            this.txtTotalPay.TabIndex = 2;
            this.txtTotalPay.Text = "Rp 0";
            // 
            // lblCashReceived
            // 
            this.lblCashReceived.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCashReceived.AutoSize = true;
            this.lblCashReceived.Name = "lblCashReceived";
            this.lblCashReceived.Text = "Uang Diterima";
            // 
            // numCashReceived
            // 
            this.numCashReceived.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numCashReceived.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numCashReceived.Name = "numCashReceived";
            this.numCashReceived.Size = new System.Drawing.Size(290, 26);
            this.numCashReceived.TabIndex = 3;
            this.numCashReceived.ThousandsSeparator = true;
            this.numCashReceived.ValueChanged += new System.EventHandler(this.numCashReceived_ValueChanged);
            // 
            // lblChange
            // 
            this.lblChange.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblChange.AutoSize = true;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblChange.Name = "lblChange";
            this.lblChange.Text = "Kembalian";
            // 
            // txtChange
            // 
            this.txtChange.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtChange.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtChange.Name = "txtChange";
            this.txtChange.ReadOnly = true;
            this.txtChange.Size = new System.Drawing.Size(290, 26);
            this.txtChange.TabIndex = 4;
            this.txtChange.Text = "Rp 0";
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.flpFooter);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 568);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelFooter.Size = new System.Drawing.Size(980, 56);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // flpFooter
            // 
            this.flpFooter.Controls.Add(this.btnCancel);
            this.flpFooter.Controls.Add(this.btnSaveAndPrint);
            this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFooter.Location = new System.Drawing.Point(20, 10);
            this.flpFooter.Name = "flpFooter";
            this.flpFooter.Size = new System.Drawing.Size(940, 36);
            this.flpFooter.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(96, 36);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Batal";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSaveAndPrint
            // 
            this.btnSaveAndPrint.Margin = new System.Windows.Forms.Padding(0);
            this.btnSaveAndPrint.Name = "btnSaveAndPrint";
            this.btnSaveAndPrint.Size = new System.Drawing.Size(190, 36);
            this.btnSaveAndPrint.TabIndex = 0;
            this.btnSaveAndPrint.Text = "Simpan & Cetak Struk";
            this.btnSaveAndPrint.Click += new System.EventHandler(this.btnSaveAndPrint_Click);
            // 
            // FrmTransactionEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 624);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(860, 560);
            this.Name = "FrmTransactionEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Entri Transaksi Penjualan (Kasir) â€” FrmTransactionEntry";
            this.panelHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.panelCartCard.ResumeLayout(false);
            this.panelCartCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartItems)).EndInit();
            this.flpCartActions.ResumeLayout(false);
            this.flpCartActions.PerformLayout();
            this.tlpBottom.ResumeLayout(false);
            this.panelPaymentCard.ResumeLayout(false);
            this.panelPaymentCard.PerformLayout();
            this.panelSummaryCard.ResumeLayout(false);
            this.tlpSummary.ResumeLayout(false);
            this.tlpSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCashReceived)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscount)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.flpFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel panelCartCard;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.FlowLayoutPanel flpCartActions;
        private System.Windows.Forms.Label lblScan;
        private System.Windows.Forms.TextBox txtScanBarcode;
        private System.Windows.Forms.Button btnScanAdd;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnEditQty;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.DataGridView dgvCartItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSku;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSellPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotalItem;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Panel panelPaymentCard;
        private System.Windows.Forms.Label lblPaymentTitle;
        private System.Windows.Forms.RadioButton rbCash;
        private System.Windows.Forms.RadioButton rbQris;
        private System.Windows.Forms.RadioButton rbTransfer;
        private System.Windows.Forms.Button btnShowQris;
        private System.Windows.Forms.Label lblQrisNote;
        private System.Windows.Forms.Panel panelSummaryCard;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.TableLayoutPanel tlpSummary;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.NumericUpDown numDiscount;
        private System.Windows.Forms.Label lblTotalPay;
        private System.Windows.Forms.TextBox txtTotalPay;
        private System.Windows.Forms.Label lblCashReceived;
        private System.Windows.Forms.NumericUpDown numCashReceived;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.TextBox txtChange;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.FlowLayoutPanel flpFooter;
        private System.Windows.Forms.Button btnSaveAndPrint;
        private System.Windows.Forms.Button btnCancel;
    }
}
