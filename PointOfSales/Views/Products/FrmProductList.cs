using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;
using PointOfSales.Views.Inventory;

namespace PointOfSales.Views.Products
{
    public partial class FrmProductList : Form
    {
        private readonly ProductController _productController = new ProductController();
        private readonly CategoryController _categoryController = new CategoryController();
        private readonly User _currentUser;
        private bool _loadingFilters = false;

        public FrmProductList() : this(null)
        {
        }

        public FrmProductList(User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _currentUser = currentUser;
            chkActive.Checked = true;
            LoadCategoryFilter();
            LoadProducts();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.Surface;
            panelToolbar.BackColor = Theme.Surface;
            panelFilter.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblHeaderTitle.ForeColor = Theme.TextPrimary;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblLegend.ForeColor = Theme.Danger;
            lblTotal.ForeColor = Theme.TextSecondary;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleDangerButton(btnDeactivate);
            Theme.StyleSecondaryButton(btnStockCard);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleGrid(dgvProducts);
        }

        private void LoadCategoryFilter()
        {
            _loadingFilters = true;
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new Category { Id = 0, Name = "Semua" });

            foreach (Category cat in _categoryController.GetAll())
            {
                cmbCategory.Items.Add(cat);
            }

            cmbCategory.SelectedIndex = 0;
            _loadingFilters = false;
        }

        private void LoadProducts()
        {
            Category selectedCat = cmbCategory.SelectedItem as Category;
            int catId = selectedCat != null ? selectedCat.Id : 0;

            List<Product> products = _productController.GetAll(txtSearch.Text, catId, chkActive.Checked);
            dgvProducts.Rows.Clear();

            foreach (Product p in products)
            {
                int idx = dgvProducts.Rows.Add(
                    p.Sku,
                    p.Name,
                    p.CategoryName,
                    Theme.FormatRupiah(p.BuyPrice),
                    Theme.FormatRupiah(p.SellPrice),
                    p.Stock,
                    p.MinStock,
                    p.IsActive ? "Aktif" : "Nonaktif");

                DataGridViewRow row = dgvProducts.Rows[idx];
                row.Tag = p;

                if (p.Stock <= p.MinStock)
                {
                    row.DefaultCellStyle.BackColor = Theme.DangerSoft;
                    row.DefaultCellStyle.ForeColor = Theme.Danger;
                }
            }

            lblTotal.Text = string.Format("Total: {0} produk", products.Count);
        }

        private Product GetSelectedProduct()
        {
            if (dgvProducts.CurrentRow == null) return null;
            return dgvProducts.CurrentRow.Tag as Product;
        }

        private void EditSelectedProduct()
        {
            Product selected = GetSelectedProduct();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Produk", "Silakan pilih produk yang ingin diubah.");
                return;
            }

            using (FrmProductEntry form = new FrmProductEntry(selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadProducts();
                }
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (FrmProductEntry form = new FrmProductEntry())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedProduct();
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            Product selected = GetSelectedProduct();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Produk", "Silakan pilih produk terlebih dahulu.");
                return;
            }

            bool targetActive = !selected.IsActive;
            string actionTitle = targetActive ? "Aktifkan Produk" : "Nonaktifkan Produk";
            string actionMsg = targetActive
                ? string.Format("Aktifkan kembali produk \"{0}\"?", selected.Name)
                : string.Format("Nonaktifkan produk \"{0}\"? Produk nonaktif tidak muncul di kasir.", selected.Name);

            if (!FrmConfirmDialog.ShowConfirm(this, actionTitle, actionMsg, targetActive ? "Aktifkan" : "Nonaktifkan"))
            {
                return;
            }

            if (!_productController.SetActiveStatus(selected.Id, targetActive, out string error))
            {
                FrmNotification.ShowError(this, "Gagal", error);
                return;
            }

            LoadProducts();
        }

        private void btnStockCard_Click(object sender, EventArgs e)
        {
            Product selected = GetSelectedProduct();
            int productId = selected != null ? selected.Id : 0;

            using (FrmStockMovementList stockForm = new FrmStockMovementList(productId, _currentUser))
            {
                stockForm.StartPosition = FormStartPosition.CenterParent;
                stockForm.ShowDialog(this);
            }

            LoadProducts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategoryFilter();
            txtSearch.Clear();
            LoadProducts();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!_loadingFilters) LoadProducts();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loadingFilters) LoadProducts();
        }

        private void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            if (!_loadingFilters) LoadProducts();
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedProduct();
            }
        }
    }
}
