namespace PointOfSales.Views.Transactions
{
    partial class FrmQrisPreview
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
            this.panelCard = new System.Windows.Forms.Panel();
            this.panelQrContainer = new System.Windows.Forms.Panel();
            this.picQris = new System.Windows.Forms.PictureBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.panelAmountBox = new System.Windows.Forms.Panel();
            this.tlpAmount = new System.Windows.Forms.TableLayoutPanel();
            this.lblAmountLabel = new System.Windows.Forms.Label();
            this.lblAmountValue = new System.Windows.Forms.Label();
            this.lblStoreName = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnConfirmPaid = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.panelQrContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picQris)).BeginInit();
            this.panelAmountBox.SuspendLayout();
            this.tlpAmount.SuspendLayout();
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
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoEllipsis = true;
            this.lblHeaderSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblHeaderSub.Location = new System.Drawing.Point(20, 47);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(440, 5);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "Minta pelanggan memindai kode QR di bawah sebelum konfirmasi.";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 12);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(287, 35);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Pembayaran QRIS Statis";
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelCard);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 64);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.panelBody.Size = new System.Drawing.Size(480, 420);
            this.panelBody.TabIndex = 1;
            // 
            // panelCard
            // 
            this.panelCard.Controls.Add(this.panelQrContainer);
            this.panelCard.Controls.Add(this.lblNote);
            this.panelCard.Controls.Add(this.panelAmountBox);
            this.panelCard.Controls.Add(this.lblStoreName);
            this.panelCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCard.Location = new System.Drawing.Point(20, 16);
            this.panelCard.Name = "panelCard";
            this.panelCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelCard.Size = new System.Drawing.Size(440, 388);
            this.panelCard.TabIndex = 0;
            this.panelCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // panelQrContainer
            // 
            this.panelQrContainer.Controls.Add(this.picQris);
            this.panelQrContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelQrContainer.Location = new System.Drawing.Point(16, 90);
            this.panelQrContainer.Name = "panelQrContainer";
            this.panelQrContainer.Padding = new System.Windows.Forms.Padding(74, 14, 74, 14);
            this.panelQrContainer.Size = new System.Drawing.Size(408, 246);
            this.panelQrContainer.TabIndex = 2;
            // 
            // picQris
            // 
            this.picQris.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picQris.Location = new System.Drawing.Point(74, 14);
            this.picQris.Name = "picQris";
            this.picQris.Size = new System.Drawing.Size(260, 218);
            this.picQris.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picQris.TabIndex = 0;
            this.picQris.TabStop = false;
            this.picQris.Paint += new System.Windows.Forms.PaintEventHandler(this.picQris_Paint);
            // 
            // lblNote
            // 
            this.lblNote.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblNote.Location = new System.Drawing.Point(16, 336);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(408, 36);
            this.lblNote.TabIndex = 3;
            this.lblNote.Text = "*Pastikan pembayaran pelanggan sudah masuk sebelum menekan konfirmasi.";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelAmountBox
            // 
            this.panelAmountBox.Controls.Add(this.tlpAmount);
            this.panelAmountBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAmountBox.Location = new System.Drawing.Point(16, 44);
            this.panelAmountBox.Name = "panelAmountBox";
            this.panelAmountBox.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.panelAmountBox.Size = new System.Drawing.Size(408, 46);
            this.panelAmountBox.TabIndex = 1;
            // 
            // tlpAmount
            // 
            this.tlpAmount.ColumnCount = 2;
            this.tlpAmount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpAmount.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpAmount.Controls.Add(this.lblAmountLabel, 0, 0);
            this.tlpAmount.Controls.Add(this.lblAmountValue, 1, 0);
            this.tlpAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAmount.Location = new System.Drawing.Point(12, 8);
            this.tlpAmount.Name = "tlpAmount";
            this.tlpAmount.RowCount = 1;
            this.tlpAmount.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAmount.Size = new System.Drawing.Size(384, 30);
            this.tlpAmount.TabIndex = 0;
            // 
            // lblAmountLabel
            // 
            this.lblAmountLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAmountLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAmountLabel.Location = new System.Drawing.Point(0, 0);
            this.lblAmountLabel.Margin = new System.Windows.Forms.Padding(0);
            this.lblAmountLabel.Name = "lblAmountLabel";
            this.lblAmountLabel.Size = new System.Drawing.Size(172, 30);
            this.lblAmountLabel.TabIndex = 0;
            this.lblAmountLabel.Text = "Total Tagihan";
            this.lblAmountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAmountValue
            // 
            this.lblAmountValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAmountValue.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblAmountValue.Location = new System.Drawing.Point(172, 0);
            this.lblAmountValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblAmountValue.Name = "lblAmountValue";
            this.lblAmountValue.Size = new System.Drawing.Size(212, 30);
            this.lblAmountValue.TabIndex = 1;
            this.lblAmountValue.Text = "Rp 0";
            this.lblAmountValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStoreName
            // 
            this.lblStoreName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStoreName.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStoreName.Location = new System.Drawing.Point(16, 16);
            this.lblStoreName.Name = "lblStoreName";
            this.lblStoreName.Size = new System.Drawing.Size(408, 28);
            this.lblStoreName.TabIndex = 0;
            this.lblStoreName.Text = "KASIRKU MINIMARKET";
            this.lblStoreName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.flpFooter);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 484);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelFooter.Size = new System.Drawing.Size(480, 56);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // flpFooter
            // 
            this.flpFooter.Controls.Add(this.btnClose);
            this.flpFooter.Controls.Add(this.btnConfirmPaid);
            this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFooter.Location = new System.Drawing.Point(20, 10);
            this.flpFooter.Name = "flpFooter";
            this.flpFooter.Size = new System.Drawing.Size(440, 36);
            this.flpFooter.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(344, 0);
            this.btnClose.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Tutup";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnConfirmPaid
            // 
            this.btnConfirmPaid.Location = new System.Drawing.Point(156, 0);
            this.btnConfirmPaid.Margin = new System.Windows.Forms.Padding(0);
            this.btnConfirmPaid.Name = "btnConfirmPaid";
            this.btnConfirmPaid.Size = new System.Drawing.Size(180, 36);
            this.btnConfirmPaid.TabIndex = 0;
            this.btnConfirmPaid.Text = "Pembayaran Diterima";
            this.btnConfirmPaid.Click += new System.EventHandler(this.btnConfirmPaid_Click);
            // 
            // FrmQrisPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 540);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmQrisPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Preview QRIS Toko â€” FrmQrisPreview";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelCard.ResumeLayout(false);
            this.panelQrContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picQris)).EndInit();
            this.panelAmountBox.ResumeLayout(false);
            this.tlpAmount.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.flpFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblStoreName;
        private System.Windows.Forms.Panel panelAmountBox;
        private System.Windows.Forms.TableLayoutPanel tlpAmount;
        private System.Windows.Forms.Label lblAmountLabel;
        private System.Windows.Forms.Label lblAmountValue;
        private System.Windows.Forms.Panel panelQrContainer;
        private System.Windows.Forms.PictureBox picQris;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.FlowLayoutPanel flpFooter;
        private System.Windows.Forms.Button btnConfirmPaid;
        private System.Windows.Forms.Button btnClose;
    }
}
