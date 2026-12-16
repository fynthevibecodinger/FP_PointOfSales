using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Categories;
using PointOfSales.Views.Common;
using PointOfSales.Views.Inventory;
using PointOfSales.Views.Products;
using PointOfSales.Views.Transactions;
using PointOfSales.Views.Users;

namespace PointOfSales.Views.Main
{
    public partial class FormMain : Form
    {
        private readonly User _currentUser;
        private readonly CultureInfo _idCulture = new CultureInfo("id-ID");
        private Form _activeChildForm;

        public FormMain()
        {
            InitializeComponent();
            ApplyTheme();
        }

        public FormMain(User currentUser) : this()
        {
            _currentUser = currentUser;
            ApplyCurrentUser();
        }

        private void ApplyCurrentUser()
        {
            if (_currentUser == null) return;

            lblUserName.Text = _currentUser.FullName;
            lblUserRole.Text = "Role: " + _currentUser.Role;
            lblUserBadge.Text = string.Format("{0} ({1})", _currentUser.FullName, _currentUser.Role);

            bool isAdmin = string.Equals(_currentUser.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            btnNavUsers.Visible = isAdmin;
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

        private void FormMain_Load(object sender, EventArgs e)
        {
            UpdateClock();
            timerClock.Start();
            OpenDashboard();
        }

        private void UpdateClock()
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy • HH:mm:ss", _idCulture);
        }

        private void SetActiveNav(Button activeBtn, string pageTitle)
        {
            Button[] navButtons =
            {
                btnNavDashboard,
                btnNavKasir,
                btnNavProduk,
                btnNavKategori,
                btnNavStok,
                btnNavRiwayat,
                btnNavUsers
            };

            foreach (Button btn in navButtons)
            {
                bool isSelected = btn == activeBtn;
                btn.BackColor = isSelected ? Theme.PrimarySoft : Theme.Surface;
                btn.ForeColor = isSelected ? Theme.PrimaryDark : Theme.TextPrimary;
                btn.Font = new Font("Segoe UI", 9.75F, isSelected ? FontStyle.Bold : FontStyle.Regular);
            }

            panelNavIndicator.Top = activeBtn.Top;
            panelNavIndicator.Height = activeBtn.Height;
            panelNavIndicator.BringToFront();
            lblPageTitle.Text = pageTitle;
        }

        private void LoadChildForm(Form childForm)
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }

            panelContent.Controls.Clear();
            panelContent.Padding = childForm is FormDashboard ? new Padding(20) : new Padding(0);

            _activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void OpenDashboard()
        {
            SetActiveNav(btnNavDashboard, "Dashboard Ringkasan");
            FormDashboard dashboard = new FormDashboard();
            dashboard.OpenKasirRequested += (s, args) => OpenKasir();
            LoadChildForm(dashboard);
        }

        private void OpenKasir()
        {
            SetActiveNav(btnNavKasir, "Kasir / Transaksi Penjualan");
            FrmTransactionEntry kasir = new FrmTransactionEntry(_currentUser);
            LoadChildForm(kasir);
        }

        private void OpenRiwayat()
        {
            SetActiveNav(btnNavRiwayat, "Riwayat Transaksi");
            FrmTransactionList listForm = new FrmTransactionList(_currentUser);
            listForm.NewTransactionRequested += (s, args) => OpenKasir();
            LoadChildForm(listForm);
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            OpenDashboard();
        }

        private void btnNavKasir_Click(object sender, EventArgs e)
        {
            OpenKasir();
        }

        private void btnNavProduk_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavProduk, "Master Produk");
            LoadChildForm(new FrmProductList(_currentUser));
        }

        private void btnNavKategori_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavKategori, "Kategori Produk");
            LoadChildForm(new FrmCategoryList());
        }

        private void btnNavStok_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavStok, "Kartu Stok & Mutasi");
            LoadChildForm(new FrmStockMovementList(0, _currentUser));
        }

        private void btnNavRiwayat_Click(object sender, EventArgs e)
        {
            OpenRiwayat();
        }

        private void btnNavUsers_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnNavUsers, "Kelola Pengguna");
            LoadChildForm(new FrmUserList(_currentUser));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (FrmConfirmDialog.ShowConfirm(
                this,
                "Konfirmasi Logout",
                "Apakah Anda yakin ingin keluar dari sesi aplikasi saat ini?",
                "Ya, Logout"))
            {
                timerClock.Stop();
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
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
    }
}
