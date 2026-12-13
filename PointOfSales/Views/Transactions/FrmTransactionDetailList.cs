using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionDetailList : Form
    {
        public FrmTransactionDetailList()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelToolbar.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelActionFooter.BackColor = Theme.Background;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblInvoiceNo.ForeColor = Theme.PrimaryDark;
            lblDate.ForeColor = Theme.TextSecondary;
            lblCashier.ForeColor = Theme.TextSecondary;
            lblMethod.ForeColor = Theme.TextSecondary;
            lblModeNote.ForeColor = Theme.TextMuted;
            lblTotalQty.ForeColor = Theme.TextSecondary;
            lblSubtotalTrx.ForeColor = Theme.PrimaryDark;

            Theme.StylePrimaryButton(btnAddItem);
            Theme.StyleSecondaryButton(btnEditQty);
            Theme.StyleDangerButton(btnRemoveItem);
            Theme.StyleSecondaryButton(btnClose);
            Theme.StyleGrid(dgvDetails);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tambah item transaksi (mode draft)
        }

        private void btnEditQty_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika ubah kuantitas item transaksi (mode draft)
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hapus item transaksi (mode draft)
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tutup form detail transaksi
        }
    }
}
