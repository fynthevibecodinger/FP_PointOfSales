namespace PointOfSales.Views.Common
{
    partial class FrmConfirmDialog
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
            this.panelAccent = new System.Windows.Forms.Panel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panelCard = new System.Windows.Forms.Panel();
            this.tlpContent = new System.Windows.Forms.TableLayoutPanel();
            this.panelIconBadge = new System.Windows.Forms.Panel();
            this.lblIcon = new System.Windows.Forms.Label();
            this.panelText = new System.Windows.Forms.Panel();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.panelBody.SuspendLayout();
            this.panelCard.SuspendLayout();
            this.tlpContent.SuspendLayout();
            this.panelIconBadge.SuspendLayout();
            this.panelText.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.flpFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelAccent
            // 
            this.panelAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAccent.Location = new System.Drawing.Point(0, 0);
            this.panelAccent.Name = "panelAccent";
            this.panelAccent.Size = new System.Drawing.Size(480, 5);
            this.panelAccent.TabIndex = 0;
            // 
            // panelBody
            // 
            this.panelBody.Controls.Add(this.panelCard);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 5);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(18, 16, 18, 16);
            this.panelBody.Size = new System.Drawing.Size(480, 159);
            this.panelBody.TabIndex = 1;
            // 
            // panelCard
            // 
            this.panelCard.Controls.Add(this.tlpContent);
            this.panelCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCard.Location = new System.Drawing.Point(18, 16);
            this.panelCard.Name = "panelCard";
            this.panelCard.Padding = new System.Windows.Forms.Padding(16);
            this.panelCard.Size = new System.Drawing.Size(444, 127);
            this.panelCard.TabIndex = 0;
            this.panelCard.Paint += new System.Windows.Forms.PaintEventHandler(this.Card_Paint);
            // 
            // tlpContent
            // 
            this.tlpContent.ColumnCount = 2;
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Controls.Add(this.panelIconBadge, 0, 0);
            this.tlpContent.Controls.Add(this.panelText, 1, 0);
            this.tlpContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContent.Location = new System.Drawing.Point(16, 16);
            this.tlpContent.Name = "tlpContent";
            this.tlpContent.RowCount = 1;
            this.tlpContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContent.Size = new System.Drawing.Size(412, 95);
            this.tlpContent.TabIndex = 0;
            // 
            // panelIconBadge
            // 
            this.panelIconBadge.Controls.Add(this.lblIcon);
            this.panelIconBadge.Location = new System.Drawing.Point(0, 4);
            this.panelIconBadge.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this.panelIconBadge.Name = "panelIconBadge";
            this.panelIconBadge.Size = new System.Drawing.Size(46, 46);
            this.panelIconBadge.TabIndex = 0;
            // 
            // lblIcon
            // 
            this.lblIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIcon.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblIcon.Location = new System.Drawing.Point(0, 0);
            this.lblIcon.Name = "lblIcon";
            this.lblIcon.Size = new System.Drawing.Size(46, 46);
            this.lblIcon.TabIndex = 0;
            this.lblIcon.Text = "!";
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelText
            // 
            this.panelText.Controls.Add(this.lblMessage);
            this.panelText.Controls.Add(this.lblTitle);
            this.panelText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelText.Location = new System.Drawing.Point(58, 0);
            this.panelText.Margin = new System.Windows.Forms.Padding(0);
            this.panelText.Name = "panelText";
            this.panelText.Size = new System.Drawing.Size(354, 95);
            this.panelText.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(354, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Konfirmasi Tindakan";
            // 
            // lblMessage
            // 
            this.lblMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMessage.Location = new System.Drawing.Point(0, 28);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(354, 67);
            this.lblMessage.TabIndex = 1;
            this.lblMessage.Text = "Apakah Anda yakin ingin melanjutkan tindakan ini? Periksa kembali data sebelum melanjutkan.";
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.flpFooter);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 164);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new System.Windows.Forms.Padding(18, 10, 18, 10);
            this.panelFooter.Size = new System.Drawing.Size(480, 56);
            this.panelFooter.TabIndex = 2;
            this.panelFooter.Paint += new System.Windows.Forms.PaintEventHandler(this.panelFooter_Paint);
            // 
            // flpFooter
            // 
            this.flpFooter.Controls.Add(this.btnCancel);
            this.flpFooter.Controls.Add(this.btnConfirm);
            this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpFooter.Location = new System.Drawing.Point(18, 10);
            this.flpFooter.Name = "flpFooter";
            this.flpFooter.Size = new System.Drawing.Size(444, 36);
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
            // btnConfirm
            // 
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(0);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(118, 36);
            this.btnConfirm.TabIndex = 0;
            this.btnConfirm.Text = "Ya, Lanjutkan";
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // FrmConfirmDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 220);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelAccent);
            this.Controls.Add(this.panelFooter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmConfirmDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Konfirmasi â€” FrmConfirmDialog";
            this.panelBody.ResumeLayout(false);
            this.panelCard.ResumeLayout(false);
            this.tlpContent.ResumeLayout(false);
            this.panelIconBadge.ResumeLayout(false);
            this.panelText.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.flpFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelAccent;
        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.TableLayoutPanel tlpContent;
        private System.Windows.Forms.Panel panelIconBadge;
        private System.Windows.Forms.Label lblIcon;
        private System.Windows.Forms.Panel panelText;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.FlowLayoutPanel flpFooter;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}
