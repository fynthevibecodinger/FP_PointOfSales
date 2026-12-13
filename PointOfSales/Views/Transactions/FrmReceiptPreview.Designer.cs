namespace PointOfSales.Views.Transactions
{
    partial class FrmReceiptPreview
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
            this.panelReceiptPaper = new System.Windows.Forms.Panel();
            this.txtReceiptPreview = new System.Windows.Forms.TextBox();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelReceiptPaper.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.flpFooter.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(480, 64);
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelHeader_Paint);
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(202, 23);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Preview Struk Transaksi";
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoEllipsis = true;
            this.lblHeaderSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblHeaderSub.Location = new System.Drawing.Point(20, 35);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(440, 17);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "Pratinjau isi struk belanja sebelum dicetak ke printer kasir.";
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelReceiptPaper);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 64);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(28, 16, 28, 16);
            this.panelBody.Size = new System.Drawing.Size(480, 440);
            this.panelBody.TabIndex = 1;
            // 
            // panelReceiptPaper
            // 
            this.panelReceiptPaper.Controls.Add(this.txtReceiptPreview);
            this.panelReceiptPaper.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelReceiptPaper.Location = new System.Drawing.Point(28, 16);
            this.panelReceiptPaper.Name = "panelReceiptPaper";
            this.panelReceiptPaper.Padding = new System.Windows.Forms.Padding(16);
            this.panelReceiptPaper.Size = new System.Drawing.Size(424, 408);
            this.panelReceiptPaper.TabIndex = 0;
            this.panelReceiptPaper.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // txtReceiptPreview
            // 
            this.txtReceiptPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReceiptPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReceiptPreview.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtReceiptPreview.Location = new System.Drawing.Point(16, 16);
            this.txtReceiptPreview.Multiline = true;
            this.txtReceiptPreview.Name = "txtReceiptPreview";
            this.txtReceiptPreview.ReadOnly = true;
            this.txtReceiptPreview.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceiptPreview.Size = new System.Drawing.Size(392, 376);
            this.txtReceiptPreview.TabIndex = 0;
            this.txtReceiptPreview.Text =
                "         KASIRKU MINIMARKET\r\n" +
                "     Jl. Contoh Retail No. 123\r\n" +
                "=====================================\r\n" +
                "No Inv  : INV-YYYYMMDD-0001\r\n" +
                "Tanggal : dd/MM/yyyy HH:mm\r\n" +
                "Kasir   : Nama Kasir\r\n" +
                "Metode  : Tunai\r\n" +
                "-------------------------------------\r\n" +
                "Nama Produk\r\n" +
                "  1 x 0                    Rp 0\r\n" +
                "-------------------------------------\r\n" +
                "Subtotal :                 Rp 0\r\n" +
                "Diskon   :                 Rp 0\r\n" +
                "Total    :                 Rp 0\r\n" +
                "Bayar    :                 Rp 0\r\n" +
                "Kembali  :                 Rp 0\r\n" +
                "=====================================\r\n" +
                "   Terima kasih telah berbelanja!\r\n";
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.flpFooter);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 504);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelFooter.Size = new System.Drawing.Size(480, 56);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // flpFooter
            // 
            this.flpFooter.Controls.Add(this.btnClose);
            this.flpFooter.Controls.Add(this.btnPrint);
            this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFooter.Location = new System.Drawing.Point(20, 10);
            this.flpFooter.Name = "flpFooter";
            this.flpFooter.Size = new System.Drawing.Size(440, 36);
            this.flpFooter.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Tutup";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Margin = new System.Windows.Forms.Padding(0);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(134, 36);
            this.btnPrint.TabIndex = 0;
            this.btnPrint.Text = "Cetak Struk";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // FrmReceiptPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 560);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReceiptPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Preview Struk Transaksi â€” FrmReceiptPreview";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelReceiptPaper.ResumeLayout(false);
            this.panelReceiptPaper.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.flpFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelReceiptPaper;
        private System.Windows.Forms.TextBox txtReceiptPreview;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.FlowLayoutPanel flpFooter;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnClose;
    }
}
