using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmReceiptPreview : Form
    {
        public FrmReceiptPreview()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelReceiptPaper.BackColor = Theme.Surface;
            txtReceiptPreview.BackColor = Theme.Surface;
            txtReceiptPreview.ForeColor = Theme.TextPrimary;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;

            Theme.StylePrimaryButton(btnPrint);
            Theme.StyleSecondaryButton(btnClose);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void panelFooter_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawTopBorder(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika cetak struk ke printer (PrintDocument)
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tutup preview struk
        }
    }
}
