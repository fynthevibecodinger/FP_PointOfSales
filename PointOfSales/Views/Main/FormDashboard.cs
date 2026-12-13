using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Main
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;

            panelBanner.BackColor = Theme.PrimarySoft;
            lblBannerTitle.ForeColor = Theme.PrimaryDark;
            lblBannerSub.ForeColor = Theme.TextSecondary;
            Theme.StylePrimaryButton(btnQuickKasir);

            Theme.StyleGrid(dgvRecentTransactions);
            Theme.StyleGrid(dgvLowStock);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void Banner_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            if (p == null) return;
            using (Pen pen = new Pen(Theme.PrimaryBorder, 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
        }

        private void btnQuickKasir_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika untuk membuka halaman Kasir di sini
        }
    }
}
