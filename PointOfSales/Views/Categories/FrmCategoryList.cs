using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Categories
{
    public partial class FrmCategoryList : Form
    {
        public FrmCategoryList()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.Surface;
            panelToolbar.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblHeaderTitle.ForeColor = Theme.TextPrimary;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblTotalCategories.ForeColor = Theme.TextSecondary;
            lblDeleteNote.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleDangerButton(btnDelete);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleSecondaryButton(btnSearch);
            Theme.StyleGrid(dgvCategories);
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
            // TODO: Tambahkan logika buka form tambah kategori
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka form ubah kategori terpilih
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika hapus kategori terpilih
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika muat ulang data kategori
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika cari kategori
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO: Tambahkan logika double-click baris untuk ubah kategori
        }
    }
}
