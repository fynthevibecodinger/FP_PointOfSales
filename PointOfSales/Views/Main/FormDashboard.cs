using System;
using System.Drawing;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;

namespace PointOfSales.Views.Main
{
    public partial class FormDashboard : Form
    {
        private readonly DashboardController _dashboardController = new DashboardController();

        public event EventHandler OpenKasirRequested;

        public FormDashboard()
        {
            InitializeComponent();
            ApplyTheme();
            LoadDashboardData();
        }

        public void LoadDashboardData()
        {
            try
            {
                DashboardSummary summary = _dashboardController.GetSummary();

                lblValOmzet.Text = Theme.FormatRupiah(summary.TodayRevenue);
                lblValTransaksi.Text = summary.TodayTransactionCount + " Nota";
                lblValProduk.Text = summary.TotalActiveProducts + " Item";
                lblValStokTipis.Text = summary.LowStockCount + " Produk";

                dgvRecentTransactions.Rows.Clear();
                foreach (Transaction trx in summary.RecentTransactions)
                {
                    dgvRecentTransactions.Rows.Add(
                        trx.InvoiceNo,
                        trx.TransactionDate.ToString("dd/MM HH:mm"),
                        trx.CashierName,
                        trx.PaymentMethod,
                        Theme.FormatRupiah(trx.TotalPay));
                }

                dgvLowStock.Rows.Clear();
                foreach (Product p in summary.LowStockProducts)
                {
                    dgvLowStock.Rows.Add(p.Sku, p.Name, p.Stock, "pcs");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            OpenKasirRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
