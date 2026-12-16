using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionList : Form
    {
        private readonly TransactionController _transactionController = new TransactionController();
        private readonly User _currentUser;

        public event EventHandler NewTransactionRequested;

        public FrmTransactionList() : this(null)
        {
        }

        public FrmTransactionList(User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUser = currentUser;

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            if (cmbMethod.Items.Count > 0 && cmbMethod.SelectedIndex < 0)
            {
                cmbMethod.SelectedIndex = 0;
            }

            txtInvoice.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadTransactions();
                }
            };

            LoadTransactions();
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

        private void LoadTransactions()
        {
            string method = cmbMethod.SelectedItem != null ? cmbMethod.SelectedItem.ToString() : "Semua";
            List<Transaction> list = _transactionController.GetAll(dtpFrom.Value, dtpTo.Value, method, txtInvoice.Text);

            dgvTransactions.Rows.Clear();
            decimal totalRevenue = 0;

            foreach (Transaction trx in list)
            {
                totalRevenue += trx.TotalPay;
                int idx = dgvTransactions.Rows.Add(
                    trx.InvoiceNo,
                    trx.TransactionDate.ToString("dd/MM/yyyy HH:mm"),
                    trx.CashierName,
                    trx.PaymentMethod,
                    Theme.FormatRupiah(trx.Subtotal),
                    Theme.FormatRupiah(trx.Discount),
                    Theme.FormatRupiah(trx.TotalPay));
                dgvTransactions.Rows[idx].Tag = trx;
            }

            lblTotalCount.Text = string.Format("Total: {0} transaksi", list.Count);
            lblTotalRevenue.Text = "Total Omzet: " + Theme.FormatRupiah(totalRevenue);
        }

        private Transaction GetSelectedTransaction()
        {
            if (dgvTransactions.CurrentRow == null) return null;
            return dgvTransactions.CurrentRow.Tag as Transaction;
        }

        private void OpenSelectedDetails()
        {
            Transaction selected = GetSelectedTransaction();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Transaksi", "Silakan pilih transaksi terlebih dahulu.");
                return;
            }

            Transaction fullTrx = _transactionController.GetWithDetails(selected.Id);
            if (fullTrx == null)
            {
                FrmNotification.ShowError(this, "Tidak Ditemukan", "Data transaksi tidak ditemukan di database.");
                return;
            }

            using (FrmTransactionDetailList detailForm = new FrmTransactionDetailList(fullTrx))
            {
                detailForm.ShowDialog(this);
            }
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
            LoadTransactions();
        }

        private void btnNewTransaction_Click(object sender, EventArgs e)
        {
            if (NewTransactionRequested != null)
            {
                NewTransactionRequested(this, EventArgs.Empty);
                return;
            }

            using (FrmTransactionEntry entry = new FrmTransactionEntry(_currentUser))
            {
                entry.ShowDialog(this);
                LoadTransactions();
            }
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            OpenSelectedDetails();
        }

        private void btnReprintReceipt_Click(object sender, EventArgs e)
        {
            Transaction selected = GetSelectedTransaction();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Transaksi", "Silakan pilih transaksi untuk mencetak ulang struk.");
                return;
            }

            Transaction fullTrx = _transactionController.GetWithDetails(selected.Id);
            if (fullTrx == null)
            {
                FrmNotification.ShowError(this, "Tidak Ditemukan", "Data transaksi tidak ditemukan.");
                return;
            }

            string receiptText = TransactionController.BuildReceiptText(fullTrx);
            using (FrmReceiptPreview receipt = new FrmReceiptPreview(receiptText))
            {
                receipt.ShowDialog(this);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtInvoice.Clear();
            cmbMethod.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            LoadTransactions();
        }

        private void dgvTransactions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenSelectedDetails();
            }
        }
    }
}
