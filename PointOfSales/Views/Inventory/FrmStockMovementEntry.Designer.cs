namespace PointOfSales.Views.Inventory
{
    partial class FrmStockMovementEntry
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
            this.panelFormCard = new System.Windows.Forms.Panel();
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtStockAfter = new System.Windows.Forms.TextBox();
            this.lblStockAfter = new System.Windows.Forms.Label();
            this.tlpBuyPrice = new System.Windows.Forms.TableLayoutPanel();
            this.lblBuyPriceHint = new System.Windows.Forms.Label();
            this.numBuyPrice = new System.Windows.Forms.NumericUpDown();
            this.lblBuyPrice = new System.Windows.Forms.Label();
            this.tlpQty = new System.Windows.Forms.TableLayoutPanel();
            this.lblQtyHint = new System.Windows.Forms.Label();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.flpMovementType = new System.Windows.Forms.FlowLayoutPanel();
            this.rbAdjustment = new System.Windows.Forms.RadioButton();
            this.rbRestock = new System.Windows.Forms.RadioButton();
            this.lblMovementType = new System.Windows.Forms.Label();
            this.txtCurrentStock = new System.Windows.Forms.TextBox();
            this.lblCurrentStock = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelFormCard.SuspendLayout();
            this.tlpFields.SuspendLayout();
            this.tlpBuyPrice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyPrice)).BeginInit();
            this.tlpQty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.flpMovementType.SuspendLayout();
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
            this.panelHeader.Size = new System.Drawing.Size(660, 64);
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
            this.lblHeaderTitle.Size = new System.Drawing.Size(272, 23);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "Entri Mutasi Stok (Masuk / Koreksi)";
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoEllipsis = true;
            this.lblHeaderSub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblHeaderSub.Location = new System.Drawing.Point(20, 35);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(620, 17);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "Catat penambahan stok dari supplier atau penyesuaian selisih stok barang.";
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelFormCard);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 64);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.panelBody.Size = new System.Drawing.Size(660, 376);
            this.panelBody.TabIndex = 1;
            // 
            // panelFormCard
            // 
            this.panelFormCard.Controls.Add(this.tlpFields);
            this.panelFormCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFormCard.Location = new System.Drawing.Point(20, 16);
            this.panelFormCard.Name = "panelFormCard";
            this.panelFormCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelFormCard.Size = new System.Drawing.Size(620, 344);
            this.panelFormCard.TabIndex = 0;
            this.panelFormCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // tlpFields
            // 
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Controls.Add(this.lblProduct, 0, 0);
            this.tlpFields.Controls.Add(this.cmbProduct, 1, 0);
            this.tlpFields.Controls.Add(this.lblCurrentStock, 0, 1);
            this.tlpFields.Controls.Add(this.txtCurrentStock, 1, 1);
            this.tlpFields.Controls.Add(this.lblMovementType, 0, 2);
            this.tlpFields.Controls.Add(this.flpMovementType, 1, 2);
            this.tlpFields.Controls.Add(this.lblQty, 0, 3);
            this.tlpFields.Controls.Add(this.tlpQty, 1, 3);
            this.tlpFields.Controls.Add(this.lblBuyPrice, 0, 4);
            this.tlpFields.Controls.Add(this.tlpBuyPrice, 1, 4);
            this.tlpFields.Controls.Add(this.lblStockAfter, 0, 5);
            this.tlpFields.Controls.Add(this.txtStockAfter, 1, 5);
            this.tlpFields.Controls.Add(this.lblNotes, 0, 6);
            this.tlpFields.Controls.Add(this.txtNotes, 1, 6);
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Location = new System.Drawing.Point(16, 16);
            this.tlpFields.Name = "tlpFields";
            this.tlpFields.RowCount = 7;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Size = new System.Drawing.Size(588, 312);
            this.tlpFields.TabIndex = 0;
            // 
            // lblProduct
            // 
            this.lblProduct.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProduct.AutoSize = true;
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Text = "Produk";
            // 
            // cmbProduct
            // 
            this.cmbProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(436, 28);
            this.cmbProduct.TabIndex = 0;
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            // 
            // lblCurrentStock
            // 
            this.lblCurrentStock.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCurrentStock.AutoSize = true;
            this.lblCurrentStock.Name = "lblCurrentStock";
            this.lblCurrentStock.Text = "Stok Saat Ini";
            // 
            // txtCurrentStock
            // 
            this.txtCurrentStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCurrentStock.Name = "txtCurrentStock";
            this.txtCurrentStock.ReadOnly = true;
            this.txtCurrentStock.Size = new System.Drawing.Size(436, 26);
            this.txtCurrentStock.TabIndex = 1;
            this.txtCurrentStock.Text = "0 pcs";
            // 
            // lblMovementType
            // 
            this.lblMovementType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMovementType.AutoSize = true;
            this.lblMovementType.Name = "lblMovementType";
            this.lblMovementType.Text = "Jenis Mutasi";
            // 
            // flpMovementType
            // 
            this.flpMovementType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMovementType.Controls.Add(this.rbRestock);
            this.flpMovementType.Controls.Add(this.rbAdjustment);
            this.flpMovementType.Margin = new System.Windows.Forms.Padding(3, 5, 3, 2);
            this.flpMovementType.Name = "flpMovementType";
            this.flpMovementType.Size = new System.Drawing.Size(436, 28);
            this.flpMovementType.TabIndex = 2;
            // 
            // rbRestock
            // 
            this.rbRestock.AutoSize = true;
            this.rbRestock.Checked = true;
            this.rbRestock.Margin = new System.Windows.Forms.Padding(0, 2, 20, 0);
            this.rbRestock.Name = "rbRestock";
            this.rbRestock.Size = new System.Drawing.Size(134, 24);
            this.rbRestock.TabIndex = 0;
            this.rbRestock.TabStop = true;
            this.rbRestock.Text = "Masuk (Restock)";
            this.rbRestock.UseVisualStyleBackColor = true;
            this.rbRestock.CheckedChanged += new System.EventHandler(this.rbMovementType_CheckedChanged);
            // 
            // rbAdjustment
            // 
            this.rbAdjustment.AutoSize = true;
            this.rbAdjustment.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.rbAdjustment.Name = "rbAdjustment";
            this.rbAdjustment.Size = new System.Drawing.Size(76, 24);
            this.rbAdjustment.TabIndex = 1;
            this.rbAdjustment.Text = "Koreksi";
            this.rbAdjustment.UseVisualStyleBackColor = true;
            this.rbAdjustment.CheckedChanged += new System.EventHandler(this.rbMovementType_CheckedChanged);
            // 
            // lblQty
            // 
            this.lblQty.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblQty.AutoSize = true;
            this.lblQty.Name = "lblQty";
            this.lblQty.Text = "Jumlah (Qty)";
            // 
            // tlpQty
            // 
            this.tlpQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpQty.ColumnCount = 2;
            this.tlpQty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpQty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpQty.Controls.Add(this.numQty, 0, 0);
            this.tlpQty.Controls.Add(this.lblQtyHint, 1, 0);
            this.tlpQty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tlpQty.Name = "tlpQty";
            this.tlpQty.RowCount = 1;
            this.tlpQty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpQty.Size = new System.Drawing.Size(436, 30);
            this.tlpQty.TabIndex = 3;
            // 
            // numQty
            // 
            this.numQty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numQty.Margin = new System.Windows.Forms.Padding(0);
            this.numQty.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numQty.Minimum = new decimal(new int[] {
            999999,
            0,
            0,
            -2147483648});
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(160, 26);
            this.numQty.TabIndex = 0;
            this.numQty.ValueChanged += new System.EventHandler(this.numQty_ValueChanged);
            // 
            // lblQtyHint
            // 
            this.lblQtyHint.AutoEllipsis = true;
            this.lblQtyHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblQtyHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblQtyHint.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblQtyHint.Name = "lblQtyHint";
            this.lblQtyHint.Text = "(Koreksi boleh negatif)";
            this.lblQtyHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBuyPrice
            // 
            this.lblBuyPrice.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBuyPrice.AutoSize = true;
            this.lblBuyPrice.Name = "lblBuyPrice";
            this.lblBuyPrice.Text = "Harga Beli / Unit";
            // 
            // tlpBuyPrice
            // 
            this.tlpBuyPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpBuyPrice.ColumnCount = 2;
            this.tlpBuyPrice.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpBuyPrice.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBuyPrice.Controls.Add(this.numBuyPrice, 0, 0);
            this.tlpBuyPrice.Controls.Add(this.lblBuyPriceHint, 1, 0);
            this.tlpBuyPrice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tlpBuyPrice.Name = "tlpBuyPrice";
            this.tlpBuyPrice.RowCount = 1;
            this.tlpBuyPrice.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBuyPrice.Size = new System.Drawing.Size(436, 30);
            this.tlpBuyPrice.TabIndex = 4;
            // 
            // numBuyPrice
            // 
            this.numBuyPrice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numBuyPrice.Margin = new System.Windows.Forms.Padding(0);
            this.numBuyPrice.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numBuyPrice.Name = "numBuyPrice";
            this.numBuyPrice.Size = new System.Drawing.Size(160, 26);
            this.numBuyPrice.TabIndex = 0;
            this.numBuyPrice.ThousandsSeparator = true;
            // 
            // lblBuyPriceHint
            // 
            this.lblBuyPriceHint.AutoEllipsis = true;
            this.lblBuyPriceHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBuyPriceHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBuyPriceHint.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblBuyPriceHint.Name = "lblBuyPriceHint";
            this.lblBuyPriceHint.Text = "(Aktif hanya untuk Masuk)";
            this.lblBuyPriceHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStockAfter
            // 
            this.lblStockAfter.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblStockAfter.AutoSize = true;
            this.lblStockAfter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblStockAfter.Name = "lblStockAfter";
            this.lblStockAfter.Text = "Stok Sesudah";
            // 
            // txtStockAfter
            // 
            this.txtStockAfter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStockAfter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtStockAfter.Name = "txtStockAfter";
            this.txtStockAfter.ReadOnly = true;
            this.txtStockAfter.Size = new System.Drawing.Size(436, 26);
            this.txtStockAfter.TabIndex = 5;
            this.txtStockAfter.Text = "0 pcs (Otomatis)";
            // 
            // lblNotes
            // 
            this.lblNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNotes.AutoSize = true;
            this.lblNotes.Margin = new System.Windows.Forms.Padding(3, 8, 3, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Text = "Keterangan";
            // 
            // txtNotes
            // 
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(436, 75);
            this.txtNotes.TabIndex = 6;
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.flpFooter);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 440);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.panelFooter.Size = new System.Drawing.Size(660, 56);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // flpFooter
            // 
            this.flpFooter.Controls.Add(this.btnCancel);
            this.flpFooter.Controls.Add(this.btnSave);
            this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFooter.Location = new System.Drawing.Point(20, 10);
            this.flpFooter.Name = "flpFooter";
            this.flpFooter.Size = new System.Drawing.Size(620, 36);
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
            // btnSave
            // 
            this.btnSave.Margin = new System.Windows.Forms.Padding(0);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 36);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Simpan";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // FrmStockMovementEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 496);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmStockMovementEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Entri Mutasi Stok (Masuk / Koreksi) â€” FrmStockMovementEntry";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelFormCard.ResumeLayout(false);
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.tlpBuyPrice.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numBuyPrice)).EndInit();
            this.tlpQty.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.flpMovementType.ResumeLayout(false);
            this.flpMovementType.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.flpFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelFormCard;
        private System.Windows.Forms.TableLayoutPanel tlpFields;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label lblCurrentStock;
        private System.Windows.Forms.TextBox txtCurrentStock;
        private System.Windows.Forms.Label lblMovementType;
        private System.Windows.Forms.FlowLayoutPanel flpMovementType;
        private System.Windows.Forms.RadioButton rbRestock;
        private System.Windows.Forms.RadioButton rbAdjustment;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.TableLayoutPanel tlpQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Label lblQtyHint;
        private System.Windows.Forms.Label lblBuyPrice;
        private System.Windows.Forms.TableLayoutPanel tlpBuyPrice;
        private System.Windows.Forms.NumericUpDown numBuyPrice;
        private System.Windows.Forms.Label lblBuyPriceHint;
        private System.Windows.Forms.Label lblStockAfter;
        private System.Windows.Forms.TextBox txtStockAfter;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.FlowLayoutPanel flpFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
