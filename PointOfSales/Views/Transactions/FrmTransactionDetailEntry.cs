using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Transactions
{
    public partial class FrmTransactionDetailEntry : Form
    {
        private readonly bool _editMode;
        private readonly TransactionDetail _existingItem;

        public TransactionDetail ResultDetail { get; private set; }

        public FrmTransactionDetailEntry() : this(new List<Product>(), null)
        {
        }

        public FrmTransactionDetailEntry(List<Product> products, TransactionDetail existingItem = null)
        {
            InitializeComponent();
            ApplyTheme();
            _existingItem = existingItem;
            _editMode = existingItem != null;

            LoadProducts(products);
            SetupInitialState();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            txtAvailableStock.BackColor = Theme.SurfaceMuted;
            txtSellPrice.BackColor = Theme.SurfaceMuted;
            txtSubtotalItem.BackColor = Theme.PrimarySoft;
            txtSubtotalItem.ForeColor = Theme.PrimaryDark;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnCancel);
        }

        private void LoadProducts(List<Product> products)
        {
            cmbProduct.Items.Clear();
            foreach (Product p in products)
            {
                if (_editMode || p.Stock > 0)
                {
                    cmbProduct.Items.Add(p);
                }
            }
        }

        private void SetupInitialState()
        {
            if (_editMode)
            {
                lblHeaderTitle.Text = "Ubah Kuantitas Item";
                btnAdd.Text = "Simpan Qty";

                for (int i = 0; i < cmbProduct.Items.Count; i++)
                {
                    Product p = cmbProduct.Items[i] as Product;
                    if (p != null && p.Id == _existingItem.ProductId)
                    {
                        cmbProduct.SelectedIndex = i;
                        break;
                    }
                }

                cmbProduct.Enabled = false;
                numQty.Value = Math.Min(numQty.Maximum, Math.Max(numQty.Minimum, _existingItem.Qty));
            }
            else
            {
                lblHeaderTitle.Text = "Tambah Item Belanja";
                btnAdd.Text = "Tambahkan";
                if (cmbProduct.Items.Count > 0)
                {
                    cmbProduct.SelectedIndex = 0;
                }
            }

            UpdatePreview();
        }

        private void UpdatePreview()
        {
            Product selected = cmbProduct.SelectedItem as Product;
            if (selected == null)
            {
                txtAvailableStock.Text = "0 pcs";
                txtSellPrice.Text = Theme.FormatRupiah(0);
                txtSubtotalItem.Text = Theme.FormatRupiah(0);
                return;
            }

            txtAvailableStock.Text = selected.Stock + " pcs";
            txtSellPrice.Text = Theme.FormatRupiah(selected.SellPrice);
            numQty.Maximum = Math.Max(1, selected.Stock);
            if (numQty.Value > numQty.Maximum)
            {
                numQty.Value = numQty.Maximum;
            }

            decimal subtotal = selected.SellPrice * numQty.Value;
            txtSubtotalItem.Text = Theme.FormatRupiah(subtotal);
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

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_editMode)
            {
                numQty.Value = 1;
            }
            UpdatePreview();
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Product selected = cmbProduct.SelectedItem as Product;
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Produk", "Tidak ada produk yang dipilih atau stok kosong.");
                return;
            }

            int qty = (int)numQty.Value;
            if (qty <= 0 || qty > selected.Stock)
            {
                FrmNotification.ShowWarning(this, "Stok Tidak Cukup", string.Format("Stok tersedia hanya {0} pcs.", selected.Stock));
                return;
            }

            ResultDetail = new TransactionDetail
            {
                ProductId = selected.Id,
                SkuSnapshot = selected.Sku,
                ProductNameSnapshot = selected.Name,
                BuyPriceSnapshot = selected.BuyPrice,
                SellPriceSnapshot = selected.SellPrice,
                Qty = qty,
                SubtotalItem = selected.SellPrice * qty
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
