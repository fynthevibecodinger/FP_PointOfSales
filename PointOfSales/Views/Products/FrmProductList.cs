using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Products
{
    public partial class FrmProductList : Form
    {
        public FrmProductList()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.Surface;
            panelToolbar.BackColor = Theme.Surface;
            panelFilter.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblHeaderTitle.ForeColor = Theme.TextPrimary;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblLegend.ForeColor = Theme.Danger;
            lblTotal.ForeColor = Theme.TextSecondary;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleDangerButton(btnDeactivate);
            Theme.StyleSecondaryButton(btnStockCard);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleGrid(dgvProducts);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka form tambah produk
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka form ubah produk terpilih
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika nonaktifkan produk terpilih
        }

        private void btnStockCard_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka kartu stok produk terpilih
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika muat ulang data produk
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika filter pencarian SKU/Nama
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika filter kategori
        }

        private void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika filter status aktif
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO: Tambahkan logika double-click baris untuk ubah produk
        }
    }
}
