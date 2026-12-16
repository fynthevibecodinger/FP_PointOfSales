using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Inventory
{
    public partial class FrmStockMovementEntry : Form
    {
        private readonly StockMovementController _movementController = new StockMovementController();
        private readonly ProductController _productController = new ProductController();
        private readonly User _currentUser;

        public FrmStockMovementEntry() : this(0, null)
        {
        }

        public FrmStockMovementEntry(int preselectedProductId, User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUser = currentUser;
            LoadProducts(preselectedProductId);
            rbRestock.Checked = true;
            UpdateMovementModeUI();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            txtCurrentStock.BackColor = Theme.SurfaceMuted;
            txtStockAfter.BackColor = Theme.PrimarySoft;
            txtStockAfter.ForeColor = Theme.PrimaryDark;
            lblQtyHint.ForeColor = Theme.TextMuted;
            lblBuyPriceHint.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnCancel);
        }

        private void LoadProducts(int preselectedProductId)
        {
            cmbProduct.Items.Clear();
            List<Product> products = _productController.GetAll(string.Empty, 0, true);
            int selectedIndex = 0;

            for (int i = 0; i < products.Count; i++)
            {
                cmbProduct.Items.Add(products[i]);
                if (preselectedProductId > 0 && products[i].Id == preselectedProductId)
                {
                    selectedIndex = i;
                }
            }

            if (cmbProduct.Items.Count > 0)
            {
                cmbProduct.SelectedIndex = selectedIndex;
            }
        }

        private void UpdateMovementModeUI()
        {
            bool isRestock = rbRestock.Checked;
            numBuyPrice.Enabled = isRestock;

            if (isRestock)
            {
                numQty.Minimum = 1;
                if (numQty.Value < 1) numQty.Value = 1;
                Product selected = cmbProduct.SelectedItem as Product;
                if (selected != null)
                {
                    numBuyPrice.Value = Math.Min(numBuyPrice.Maximum, Math.Max(0, selected.BuyPrice));
                }
            }
            else
            {
                numQty.Minimum = -999999;
                numBuyPrice.Value = 0;
            }

            UpdateStockPreview();
        }

        private void UpdateStockPreview()
        {
            Product selected = cmbProduct.SelectedItem as Product;
            if (selected == null)
            {
                txtCurrentStock.Text = "0 pcs";
                txtStockAfter.Text = "0 pcs";
                return;
            }

            txtCurrentStock.Text = selected.Stock + " pcs";
            int after = selected.Stock + (int)numQty.Value;
            txtStockAfter.Text = after + " pcs";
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
            Product selected = cmbProduct.SelectedItem as Product;
            if (selected != null && rbRestock.Checked)
            {
                numBuyPrice.Value = Math.Min(numBuyPrice.Maximum, Math.Max(0, selected.BuyPrice));
            }
            UpdateStockPreview();
        }

        private void rbMovementType_CheckedChanged(object sender, EventArgs e)
        {
            UpdateMovementModeUI();
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockPreview();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Product selected = cmbProduct.SelectedItem as Product;
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Validasi Mutasi", "Silakan pilih produk terlebih dahulu.");
                return;
            }

            string movementType = rbRestock.Checked ? "Masuk" : "Koreksi";
            string staffName = _currentUser != null ? _currentUser.FullName : "Admin";

            if (!_movementController.RecordMovement(
                selected.Id,
                movementType,
                (int)numQty.Value,
                numBuyPrice.Value,
                staffName,
                txtNotes.Text,
                out string error))
            {
                FrmNotification.ShowWarning(this, "Validasi Mutasi", error);
                return;
            }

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
