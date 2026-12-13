using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Inventory
{
    public partial class FrmStockMovementList : Form
    {
        public FrmStockMovementList()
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
            lblNote.ForeColor = Theme.TextMuted;
            lblCurrentStock.ForeColor = Theme.PrimaryDark;
            lblTotalMovements.ForeColor = Theme.TextSecondary;

            Theme.StyleSecondaryButton(btnShow);
            Theme.StylePrimaryButton(btnRecordMovement);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleGrid(dgvMovements);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika tampilkan riwayat mutasi stok sesuai filter
        }

        private void btnRecordMovement_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka form catat mutasi stok (Masuk / Koreksi)
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika muat ulang data mutasi stok
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika saat pilihan produk berubah
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika saat filter jenis mutasi berubah
        }
    }
}
