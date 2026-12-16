using System;
using System.Windows.Forms;
using PointOfSales.Models.Entity;
using PointOfSales.UI;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionDetailList : Form
    {
        private readonly Transaction _transaction;

        public FrmTransactionDetailList() : this(null)
        {
        }

        public FrmTransactionDetailList(Transaction transaction)
        {
            InitializeComponent();
            ApplyTheme();
            _transaction = transaction;
            LoadTransactionDetails();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelToolbar.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelActionFooter.BackColor = Theme.Background;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblInvoiceNo.ForeColor = Theme.PrimaryDark;
            lblDate.ForeColor = Theme.TextSecondary;
            lblCashier.ForeColor = Theme.TextSecondary;
            lblMethod.ForeColor = Theme.TextSecondary;
            lblModeNote.ForeColor = Theme.TextMuted;
            lblTotalQty.ForeColor = Theme.TextSecondary;
            lblSubtotalTrx.ForeColor = Theme.PrimaryDark;

            Theme.StylePrimaryButton(btnAddItem);
            Theme.StyleSecondaryButton(btnEditQty);
            Theme.StyleDangerButton(btnRemoveItem);
            Theme.StyleSecondaryButton(btnClose);
            Theme.StyleGrid(dgvDetails);
        }

        private void LoadTransactionDetails()
        {
            if (_transaction == null) return;

            lblInvoiceNo.Text = "No Invoice: " + _transaction.InvoiceNo;
            lblDate.Text = "Tanggal: " + _transaction.TransactionDate.ToString("dd/MM/yyyy HH:mm");
            lblCashier.Text = "Kasir: " + _transaction.CashierName;
            lblMethod.Text = "Metode: " + _transaction.PaymentMethod;

            btnAddItem.Enabled = false;
            btnEditQty.Enabled = false;
            btnRemoveItem.Enabled = false;
            lblModeNote.Text = "Mode baca-saja untuk transaksi yang sudah tersimpan.";

            dgvDetails.Rows.Clear();
            int no = 1;
            int totalQty = 0;

            foreach (TransactionDetail d in _transaction.Details)
            {
                totalQty += d.Qty;
                dgvDetails.Rows.Add(
                    no++,
                    d.SkuSnapshot,
                    d.ProductNameSnapshot,
                    Theme.FormatRupiah(d.BuyPriceSnapshot),
                    Theme.FormatRupiah(d.SellPriceSnapshot),
                    d.Qty,
                    Theme.FormatRupiah(d.SubtotalItem));
            }

            lblTotalQty.Text = string.Format("Total Item: {0} pcs", totalQty);
            lblSubtotalTrx.Text = "Total Bayar: " + Theme.FormatRupiah(_transaction.TotalPay);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
        }

        private void btnEditQty_Click(object sender, EventArgs e)
        {
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
