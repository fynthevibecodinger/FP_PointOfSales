namespace PointOfSales.Views.Transactions
{
    partial class FrmTransactionDetailList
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
            this.lblMethod = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelGridCard = new System.Windows.Forms.Panel();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSku = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductSnapshot = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuyPriceSnap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSellPriceSnap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotalItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSpacer = new System.Windows.Forms.Panel();
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.tlpToolbar = new System.Windows.Forms.TableLayoutPanel();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnEditQty = new System.Windows.Forms.Button();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.lblModeNote = new System.Windows.Forms.Label();
            this.panelActionFooter = new System.Windows.Forms.Panel();
            this.flpClose = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panelStatusBar = new System.Windows.Forms.Panel();
            this.tlpStatus = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalQty = new System.Windows.Forms.Label();
            this.lblSubtotalTrx = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.panelToolbar.SuspendLayout();
            this.tlpToolbar.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.panelActionFooter.SuspendLayout();
            this.flpClose.SuspendLayout();
            this.panelStatusBar.SuspendLayout();
            this.tlpStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.tlpHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelHeader.Size = new System.Drawing.Size(1020, 48);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 4;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpHeader.Controls.Add(this.lblInvoiceNo, 0, 0);
            this.tlpHeader.Controls.Add(this.lblDate, 1, 0);
            this.tlpHeader.Controls.Add(this.lblCashier, 2, 0);
            this.tlpHeader.Controls.Add(this.lblMethod, 3, 0);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(20, 10);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 1;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHeader.Size = new System.Drawing.Size(980, 28);
            this.tlpHeader.TabIndex = 0;
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoEllipsis = true;
            this.lblInvoiceNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoiceNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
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
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCashier
            // 
            this.lblCashier.AutoEllipsis = true;
            this.lblCashier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCashier.Margin = new System.Windows.Forms.Padding(0);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Text = "Kasir: -";
            this.lblCashier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMethod
            // 
            this.lblMethod.AutoEllipsis = true;
            this.lblMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMethod.Margin = new System.Windows.Forms.Padding(0);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Text = "Metode: -";
            this.lblMethod.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelGridCard);
            this.panelBody.Controls.Add(this.panelSpacer);
            this.panelBody.Controls.Add(this.panelToolbar);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 48);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 8);
            this.panelBody.Size = new System.Drawing.Size(1020, 456);
            this.panelBody.TabIndex = 1;
            // 
            // panelToolbar
            // 
            this.panelToolbar.AutoSize = true;
            this.panelToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelToolbar.Controls.Add(this.tlpToolbar);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(20, 16);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.panelToolbar.Size = new System.Drawing.Size(980, 56);
            this.panelToolbar.TabIndex = 0;
            this.panelToolbar.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // tlpToolbar
            // 
            this.tlpToolbar.AutoSize = true;
            this.tlpToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpToolbar.ColumnCount = 2;
            this.tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpToolbar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpToolbar.Controls.Add(this.flpActions, 0, 0);
            this.tlpToolbar.Controls.Add(this.lblModeNote, 1, 0);
            this.tlpToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpToolbar.Location = new System.Drawing.Point(12, 10);
            this.tlpToolbar.Name = "tlpToolbar";
            this.tlpToolbar.RowCount = 1;
            this.tlpToolbar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpToolbar.Size = new System.Drawing.Size(956, 36);
            this.tlpToolbar.TabIndex = 0;
            // 
            // flpActions
            // 
            this.flpActions.AutoSize = true;
            this.flpActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpActions.Controls.Add(this.btnAddItem);
            this.flpActions.Controls.Add(this.btnEditQty);
            this.flpActions.Controls.Add(this.btnRemoveItem);
            this.flpActions.Location = new System.Drawing.Point(0, 0);
            this.flpActions.Margin = new System.Windows.Forms.Padding(0);
            this.flpActions.Name = "flpActions";
            this.flpActions.Size = new System.Drawing.Size(384, 36);
            this.flpActions.TabIndex = 0;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(142, 36);
            this.btnAddItem.TabIndex = 0;
            this.btnAddItem.Text = "+ Tambah Item";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnEditQty
            // 
            this.btnEditQty.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnEditQty.Name = "btnEditQty";
            this.btnEditQty.Size = new System.Drawing.Size(110, 36);
            this.btnEditQty.TabIndex = 1;
            this.btnEditQty.Text = "Ubah Qty";
            this.btnEditQty.Click += new System.EventHandler(this.btnEditQty_Click);
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Margin = new System.Windows.Forms.Padding(0);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(116, 36);
            this.btnRemoveItem.TabIndex = 2;
            this.btnRemoveItem.Text = "Hapus Item";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // lblModeNote
            // 
            this.lblModeNote.AutoEllipsis = true;
            this.lblModeNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblModeNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblModeNote.Location = new System.Drawing.Point(396, 0);
            this.lblModeNote.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblModeNote.Name = "lblModeNote";
            this.lblModeNote.Size = new System.Drawing.Size(560, 36);
            this.lblModeNote.TabIndex = 1;
            this.lblModeNote.Text = "*Tombol edit aktif saat transaksi draft; read-only pada riwayat transaksi selesai";
            this.lblModeNote.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelSpacer
            // 
            this.panelSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSpacer.Location = new System.Drawing.Point(20, 72);
            this.panelSpacer.Name = "panelSpacer";
            this.panelSpacer.Size = new System.Drawing.Size(980, 12);
            this.panelSpacer.TabIndex = 1;
            // 
            // panelGridCard
            // 
            this.panelGridCard.Controls.Add(this.dgvDetails);
            this.panelGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGridCard.Location = new System.Drawing.Point(20, 84);
            this.panelGridCard.Name = "panelGridCard";
            this.panelGridCard.Padding = new System.Windows.Forms.Padding(12);
            this.panelGridCard.Size = new System.Drawing.Size(980, 364);
            this.panelGridCard.TabIndex = 2;
            this.panelGridCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // dgvDetails
            // 
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.colSku,
            this.colProductSnapshot,
            this.colBuyPriceSnap,
            this.colSellPriceSnap,
            this.colQty,
            this.colSubtotalItem});
            this.dgvDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetails.Location = new System.Drawing.Point(12, 12);
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.Size = new System.Drawing.Size(956, 340);
            this.dgvDetails.TabIndex = 0;
            // 
            // colNo
            // 
            this.colNo.FillWeight = 40F;
            this.colNo.HeaderText = "No";
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            // 
            // colSku
            // 
            this.colSku.FillWeight = 80F;
            this.colSku.HeaderText = "SKU";
            this.colSku.Name = "colSku";
            this.colSku.ReadOnly = true;
            // 
            // colProductSnapshot
            // 
            this.colProductSnapshot.FillWeight = 175F;
            this.colProductSnapshot.HeaderText = "Nama Produk (Snapshot)";
            this.colProductSnapshot.Name = "colProductSnapshot";
            this.colProductSnapshot.ReadOnly = true;
            // 
            // colBuyPriceSnap
            // 
            this.colBuyPriceSnap.FillWeight = 90F;
            this.colBuyPriceSnap.HeaderText = "H. Beli (Snap)";
            this.colBuyPriceSnap.Name = "colBuyPriceSnap";
            this.colBuyPriceSnap.ReadOnly = true;
            // 
            // colSellPriceSnap
            // 
            this.colSellPriceSnap.FillWeight = 90F;
            this.colSellPriceSnap.HeaderText = "H. Jual (Snap)";
            this.colSellPriceSnap.Name = "colSellPriceSnap";
            this.colSellPriceSnap.ReadOnly = true;
            // 
            // colQty
            // 
            this.colQty.FillWeight = 50F;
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
            // panelActionFooter
            // 
            this.panelActionFooter.Controls.Add(this.flpClose);
            this.panelActionFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActionFooter.Location = new System.Drawing.Point(0, 504);
            this.panelActionFooter.Name = "panelActionFooter";
            this.panelActionFooter.Padding = new System.Windows.Forms.Padding(20, 6, 20, 10);
            this.panelActionFooter.Size = new System.Drawing.Size(1020, 52);
            this.panelActionFooter.TabIndex = 2;
            // 
            // flpClose
            // 
            this.flpClose.Controls.Add(this.btnClose);
            this.flpClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpClose.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpClose.Location = new System.Drawing.Point(20, 6);
            this.flpClose.Name = "flpClose";
            this.flpClose.Size = new System.Drawing.Size(980, 36);
            this.flpClose.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Margin = new System.Windows.Forms.Padding(0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(104, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Tutup";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelStatusBar
            // 
            this.panelStatusBar.Controls.Add(this.tlpStatus);
            this.panelStatusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatusBar.Location = new System.Drawing.Point(0, 556);
            this.panelStatusBar.Name = "panelStatusBar";
            this.panelStatusBar.Padding = new System.Windows.Forms.Padding(20, 6, 20, 6);
            this.panelStatusBar.Size = new System.Drawing.Size(1020, 38);
            this.panelStatusBar.TabIndex = 3;
            this.panelStatusBar.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // tlpStatus
            // 
            this.tlpStatus.ColumnCount = 2;
            this.tlpStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStatus.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStatus.Controls.Add(this.lblTotalQty, 0, 0);
            this.tlpStatus.Controls.Add(this.lblSubtotalTrx, 1, 0);
            this.tlpStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStatus.Location = new System.Drawing.Point(20, 6);
            this.tlpStatus.Name = "tlpStatus";
            this.tlpStatus.RowCount = 1;
            this.tlpStatus.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpStatus.Size = new System.Drawing.Size(980, 26);
            this.tlpStatus.TabIndex = 0;
            // 
            // lblTotalQty
            // 
            this.lblTotalQty.AutoEllipsis = true;
            this.lblTotalQty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalQty.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblTotalQty.Location = new System.Drawing.Point(0, 0);
            this.lblTotalQty.Margin = new System.Windows.Forms.Padding(0);
            this.lblTotalQty.Name = "lblTotalQty";
            this.lblTotalQty.Size = new System.Drawing.Size(490, 26);
            this.lblTotalQty.TabIndex = 0;
            this.lblTotalQty.Text = "Total Kuantitas: 0 pcs";
            this.lblTotalQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotalTrx
            // 
            this.lblSubtotalTrx.AutoEllipsis = true;
            this.lblSubtotalTrx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtotalTrx.Font = new System.Drawing.Font("Segoe UI Semibold", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblSubtotalTrx.Location = new System.Drawing.Point(490, 0);
            this.lblSubtotalTrx.Margin = new System.Windows.Forms.Padding(0);
            this.lblSubtotalTrx.Name = "lblSubtotalTrx";
            this.lblSubtotalTrx.Size = new System.Drawing.Size(490, 26);
            this.lblSubtotalTrx.TabIndex = 1;
            this.lblSubtotalTrx.Text = "Subtotal Transaksi: Rp 0";
            this.lblSubtotalTrx.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmTransactionDetailList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 594);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelActionFooter);
            this.Controls.Add(this.panelStatusBar);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(860, 480);
            this.Name = "FrmTransactionDetailList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Daftar Item Transaksi â€” FrmTransactionDetailList";
            this.panelHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.tlpToolbar.ResumeLayout(false);
            this.tlpToolbar.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.panelActionFooter.ResumeLayout(false);
            this.flpClose.ResumeLayout(false);
            this.panelStatusBar.ResumeLayout(false);
            this.tlpStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.TableLayoutPanel tlpToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnEditQty;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Label lblModeNote;
        private System.Windows.Forms.Panel panelSpacer;
        private System.Windows.Forms.Panel panelGridCard;
        private System.Windows.Forms.DataGridView dgvDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSku;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductSnapshot;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuyPriceSnap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSellPriceSnap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotalItem;
        private System.Windows.Forms.Panel panelActionFooter;
        private System.Windows.Forms.FlowLayoutPanel flpClose;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelStatusBar;
        private System.Windows.Forms.TableLayoutPanel tlpStatus;
        private System.Windows.Forms.Label lblTotalQty;
        private System.Windows.Forms.Label lblSubtotalTrx;
    }
}
