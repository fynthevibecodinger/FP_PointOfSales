using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionEntry : Form
    {
        private readonly TransactionController _transactionController = new TransactionController();
        private readonly ProductController _productController = new ProductController();
        private readonly User _currentUser;
        private readonly List<TransactionDetail> _cart = new List<TransactionDetail>();

        private string _invoiceNo;
        private decimal _subtotal;
        private decimal _totalPay;

        public FrmTransactionEntry() : this(null)
        {
        }

        public FrmTransactionEntry(User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUser = currentUser;
            ResetTransaction();
            this.Load += (s, e) => this.BeginInvoke((Action)(() => txtScanBarcode.Focus()));
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelCartCard.BackColor = Theme.Surface;
            panelPaymentCard.BackColor = Theme.Surface;
            panelSummaryCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblInvoiceNo.ForeColor = Theme.PrimaryDark;
            lblDate.ForeColor = Theme.TextSecondary;
            lblCashier.ForeColor = Theme.TextSecondary;
            lblQrisNote.ForeColor = Theme.TextMuted;

            txtSubtotal.BackColor = Theme.SurfaceMuted;
            txtTotalPay.BackColor = Theme.PrimarySoft;
            txtTotalPay.ForeColor = Theme.PrimaryDark;
            txtChange.BackColor = Theme.SuccessSoft;
            txtChange.ForeColor = Theme.Success;

            Theme.StyleSecondaryButton(btnScanAdd);
            Theme.StylePrimaryButton(btnAddItem);
            Theme.StyleSecondaryButton(btnEditQty);
            Theme.StyleDangerButton(btnRemoveItem);
            Theme.StyleSecondaryButton(btnShowQris);
            Theme.StylePrimaryButton(btnSaveAndPrint);
            Theme.StyleSecondaryButton(btnCancel);
            Theme.StyleGrid(dgvCartItems);
        }

        private void ResetTransaction()
        {
            _cart.Clear();
            _invoiceNo = _transactionController.GenerateNextInvoiceNo();
            lblInvoiceNo.Text = "No Invoice: " + _invoiceNo;
            lblDate.Text = "Tanggal: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            lblCashier.Text = "Kasir: " + (_currentUser != null ? _currentUser.FullName : "Kasir");

            numDiscount.Value = 0;
            numCashReceived.Value = 0;
            rbCash.Checked = true;

            RefreshCartGrid();
            UpdatePaymentModeUI();
            txtScanBarcode.Clear();
            txtScanBarcode.Focus();
        }

        private void RefreshCartGrid()
        {
            dgvCartItems.Rows.Clear();
            _subtotal = 0;

            foreach (TransactionDetail item in _cart)
            {
                _subtotal += item.SubtotalItem;
                int idx = dgvCartItems.Rows.Add(
                    item.SkuSnapshot,
                    item.ProductNameSnapshot,
                    Theme.FormatRupiah(item.SellPriceSnapshot),
                    item.Qty,
                    Theme.FormatRupiah(item.SubtotalItem));
                dgvCartItems.Rows[idx].Tag = item;
            }

            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            decimal discount = numDiscount.Value;
            if (discount > _subtotal)
            {
                discount = _subtotal;
            }

            _totalPay = Math.Max(0, _subtotal - discount);
            txtSubtotal.Text = Theme.FormatRupiah(_subtotal);
            txtTotalPay.Text = Theme.FormatRupiah(_totalPay);

            if (!rbCash.Checked)
            {
                numCashReceived.Value = Math.Min(numCashReceived.Maximum, _totalPay);
            }

            decimal change = numCashReceived.Value - _totalPay;
            txtChange.Text = change >= 0
                ? Theme.FormatRupiah(change)
                : "-" + Theme.FormatRupiah(Math.Abs(change));
            txtChange.ForeColor = change >= 0 ? Theme.Success : Theme.Danger;
        }

        private void UpdatePaymentModeUI()
        {
            bool isCash = rbCash.Checked;
            bool isQris = rbQris.Checked;

            numCashReceived.Enabled = isCash;
            btnShowQris.Enabled = isQris;
            RecalculateTotals();
        }

        private TransactionDetail GetSelectedCartItem()
        {
            if (dgvCartItems.CurrentRow == null) return null;
            return dgvCartItems.CurrentRow.Tag as TransactionDetail;
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void panelFooter_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawTopBorder(sender, e);
        }

        private void SelectProductInGrid(int productId)
        {
            foreach (DataGridViewRow row in dgvCartItems.Rows)
            {
                TransactionDetail detail = row.Tag as TransactionDetail;
                if (detail != null && detail.ProductId == productId)
                {
                    row.Selected = true;
                    dgvCartItems.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void ProcessBarcodeScan()
        {
            string code = txtScanBarcode.Text.Trim();
            if (string.IsNullOrEmpty(code))
            {
                txtScanBarcode.Focus();
                return;
            }

            Product product = _productController.GetBySku(code);
            if (product == null)
            {
                FrmNotification.ShowWarning(
                    this,
                    "Produk Tidak Ditemukan",
                    string.Format("Kode SKU/Barcode \"{0}\" tidak ditemukan atau produk sedang nonaktif.", code));
                txtScanBarcode.SelectAll();
                txtScanBarcode.Focus();
                return;
            }

            if (product.Stock <= 0)
            {
                FrmNotification.ShowWarning(
                    this,
                    "Stok Habis",
                    string.Format("Stok produk \"{0}\" saat ini kosong (0 pcs).", product.Name));
                txtScanBarcode.SelectAll();
                txtScanBarcode.Focus();
                return;
            }

            TransactionDetail existing = _cart.Find(x => x.ProductId == product.Id);
            if (existing != null)
            {
                if (existing.Qty + 1 > product.Stock)
                {
                    FrmNotification.ShowWarning(
                        this,
                        "Stok Terbatas",
                        string.Format("Total qty untuk \"{0}\" sudah mencapai batas stok tersedia ({1} pcs).", product.Name, product.Stock));
                    txtScanBarcode.SelectAll();
                    txtScanBarcode.Focus();
                    return;
                }

                existing.Qty += 1;
                existing.SubtotalItem = existing.SellPriceSnapshot * existing.Qty;
            }
            else
            {
                _cart.Add(new TransactionDetail
                {
                    ProductId = product.Id,
                    SkuSnapshot = product.Sku,
                    ProductNameSnapshot = product.Name,
                    BuyPriceSnapshot = product.BuyPrice,
                    SellPriceSnapshot = product.SellPrice,
                    Qty = 1,
                    SubtotalItem = product.SellPrice
                });
            }

            RefreshCartGrid();
            SelectProductInGrid(product.Id);
            txtScanBarcode.Clear();
            txtScanBarcode.Focus();
        }

        private void txtScanBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                ProcessBarcodeScan();
            }
        }

        private void btnScanAdd_Click(object sender, EventArgs e)
        {
            ProcessBarcodeScan();
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            List<Product> activeProducts = _productController.GetAll(string.Empty, 0, true);
            using (FrmTransactionDetailEntry form = new FrmTransactionDetailEntry(activeProducts))
            {
                if (form.ShowDialog(this) != DialogResult.OK || form.ResultDetail == null)
                {
                    return;
                }

                TransactionDetail incoming = form.ResultDetail;
                TransactionDetail existing = _cart.Find(x => x.ProductId == incoming.ProductId);
                Product prod = activeProducts.Find(p => p.Id == incoming.ProductId);
                int maxStock = prod != null ? prod.Stock : incoming.Qty;

                if (existing != null)
                {
                    int combinedQty = existing.Qty + incoming.Qty;
                    if (combinedQty > maxStock)
                    {
                        FrmNotification.ShowWarning(
                            this,
                            "Stok Terbatas",
                            string.Format("Total qty untuk \"{0}\" melebihi stok tersedia ({1} pcs).", incoming.ProductNameSnapshot, maxStock));
                        return;
                    }
                    existing.Qty = combinedQty;
                    existing.SubtotalItem = existing.SellPriceSnapshot * existing.Qty;
                }
                else
                {
                    _cart.Add(incoming);
                }

                RefreshCartGrid();
            }
        }

        private void btnEditQty_Click(object sender, EventArgs e)
        {
            TransactionDetail selected = GetSelectedCartItem();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Item", "Silakan pilih item di keranjang untuk mengubah kuantitas.");
                return;
            }

            List<Product> activeProducts = _productController.GetAll(string.Empty, 0, true);
            using (FrmTransactionDetailEntry form = new FrmTransactionDetailEntry(activeProducts, selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultDetail != null)
                {
                    selected.Qty = form.ResultDetail.Qty;
                    selected.SubtotalItem = form.ResultDetail.SubtotalItem;
                    RefreshCartGrid();
                }
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            TransactionDetail selected = GetSelectedCartItem();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Item", "Silakan pilih item yang ingin dihapus dari keranjang.");
                return;
            }

            _cart.Remove(selected);
            RefreshCartGrid();
        }

        private void btnShowQris_Click(object sender, EventArgs e)
        {
            using (FrmQrisPreview qris = new FrmQrisPreview(_totalPay))
            {
                if (qris.ShowDialog(this) == DialogResult.OK)
                {
                    numCashReceived.Value = Math.Min(numCashReceived.Maximum, _totalPay);
                    RecalculateTotals();
                }
            }
        }

        private void rbPaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePaymentModeUI();
        }

        private void numDiscount_ValueChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void numCashReceived_ValueChanged(object sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                FrmNotification.ShowWarning(this, "Keranjang Kosong", "Tambahkan minimal satu produk sebelum menyimpan transaksi.");
                return;
            }

            if (numDiscount.Value > _subtotal)
            {
                FrmNotification.ShowWarning(this, "Diskon Tidak Valid", "Diskon tidak boleh melebihi subtotal belanja.");
                return;
            }

            if (numCashReceived.Value < _totalPay)
            {
                FrmNotification.ShowWarning(this, "Pembayaran Kurang", "Nominal uang diterima masih kurang dari total bayar.");
                return;
            }

            string method = rbQris.Checked ? "QRIS" : (rbTransfer.Checked ? "Transfer" : "Tunai");
            decimal cashReceived = numCashReceived.Value;
            decimal changeAmount = Math.Max(0, cashReceived - _totalPay);

            Transaction trx = new Transaction
            {
                InvoiceNo = _invoiceNo,
                UserId = _currentUser != null ? _currentUser.Id : 1,
                CashierName = _currentUser != null ? _currentUser.FullName : "Kasir",
                PaymentMethod = method,
                Subtotal = _subtotal,
                Discount = numDiscount.Value,
                TotalPay = _totalPay,
                CashReceived = cashReceived,
                ChangeAmount = changeAmount,
                Details = new List<TransactionDetail>(_cart)
            };

            if (!_transactionController.SaveTransaction(trx, out string error))
            {
                FrmNotification.ShowError(this, "Gagal Menyimpan Transaksi", error);
                return;
            }

            string receiptText = TransactionController.BuildReceiptText(trx);
            using (FrmReceiptPreview receipt = new FrmReceiptPreview(receiptText))
            {
                receipt.ShowDialog(this);
            }

            if (this.Modal)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                ResetTransaction();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_cart.Count > 0 && !FrmConfirmDialog.ShowConfirm(
                this,
                "Batalkan Transaksi",
                "Keranjang belanja masih berisi item. Yakin ingin membatalkan transaksi ini?",
                "Ya, Batalkan"))
            {
                return;
            }

            if (this.Modal)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
            else
            {
                ResetTransaction();
            }
        }
    }
}
