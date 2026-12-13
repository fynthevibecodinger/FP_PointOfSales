using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionList : Form
    {
        public FrmTransactionList()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.Surface;
            panelFilter.BackColor = Theme.Surface;
            panelToolbar.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblHeaderTitle.ForeColor = Theme.TextPrimary;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblTotalCount.ForeColor = Theme.TextSecondary;
            lblTotalRevenue.ForeColor = Theme.PrimaryDark;

            Theme.StyleSecondaryButton(btnFilter);
            Theme.StylePrimaryButton(btnNewTransaction);
            Theme.StyleSecondaryButton(btnViewDetails);
            Theme.StyleSecondaryButton(btnReprintReceipt);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleGrid(dgvTransactions);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika filter daftar transaksi berdasarkan tanggal, metode, dan no invoice
        }

        private void btnNewTransaction_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka form entri transaksi baru (kasir)
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka daftar detail item transaksi terpilih
        }

        private void btnReprintReceipt_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika cetak ulang struk transaksi terpilih
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika muat ulang data transaksi
        }

        private void dgvTransactions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO: Tambahkan logika double-click baris untuk melihat detail transaksi
        }
    }
}
