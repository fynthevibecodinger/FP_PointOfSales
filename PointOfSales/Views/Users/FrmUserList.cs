using System;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Users
{
    public partial class FrmUserList : Form
    {
        public FrmUserList()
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
            lblTotalUsers.ForeColor = Theme.TextSecondary;
            lblHint.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleDangerButton(btnDeactivateDelete);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleSecondaryButton(btnSearch);
            Theme.StyleGrid(dgvUsers);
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
            // TODO: Tambahkan logika buka form tambah pengguna
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika buka form ubah pengguna terpilih
        }

        private void btnDeactivateDelete_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika nonaktifkan / hapus pengguna terpilih
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika muat ulang daftar pengguna
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika cari pengguna berdasarkan kata kunci dan role
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // TODO: Tambahkan logika double-click baris untuk ubah data pengguna
        }
    }
}
