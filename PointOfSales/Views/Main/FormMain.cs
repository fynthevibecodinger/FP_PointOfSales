using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.UI;

namespace PointOfSales.Views.Main
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelSidebar.BackColor = Theme.Surface;
            panelLogo.BackColor = Theme.Primary;
            panelTopBar.BackColor = Theme.Surface;
            panelContent.BackColor = Theme.Background;
            panelNavIndicator.BackColor = Theme.Primary;

            lblUserBadge.BackColor = Theme.PrimarySoft;
            lblUserBadge.ForeColor = Theme.PrimaryDark;
            Theme.StyleDangerButton(btnLogout);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika navigasi ke halaman Dashboard di sini
        }

        private void btnNavKasir_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika navigasi ke halaman Kasir di sini
        }

        private void btnNavProduk_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika navigasi ke halaman Produk di sini
        }

        private void btnNavRiwayat_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika navigasi ke halaman Riwayat di sini
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika konfirmasi dan proses Logout di sini
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            // TODO: Tambahkan logika update jam/tanggal di sini
        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawLine(pen, panelSidebar.Width - 1, 0, panelSidebar.Width - 1, panelSidebar.Height);
            }
        }

        private void panelTopBar_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawLine(pen, 0, panelTopBar.Height - 1, panelTopBar.Width, panelTopBar.Height - 1);
            }
        }

        private void panelSidebarFooter_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Theme.Border, 1))
            {
                e.Graphics.DrawLine(pen, 12, 0, panelSidebarFooter.Width - 12, 0);
            }
        }

        private void lblPageTitle_Click(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}
