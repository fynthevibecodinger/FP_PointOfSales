using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;

namespace PointOfSales.Views.Inventory
{
    public partial class FrmStockMovementList : Form
    {
        private readonly StockMovementController _movementController = new StockMovementController();
        private readonly ProductController _productController = new ProductController();
        private readonly User _currentUser;
        private readonly int _preselectedProductId;
        private bool _loadingFilters = false;

        public FrmStockMovementList() : this(0, null)
        {
        }

        public FrmStockMovementList(int preselectedProductId, User currentUser)
        {
            InitializeComponent();
            ApplyTheme();
            _preselectedProductId = preselectedProductId;
            _currentUser = currentUser;

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            if (cmbType.Items.Count > 0 && cmbType.SelectedIndex < 0)
            {
                cmbType.SelectedIndex = 0;
            }

            LoadProductFilter();
            LoadMovements();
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
            lblNote.ForeColor = Theme.TextMuted;
            lblCurrentStock.ForeColor = Theme.PrimaryDark;
            lblTotalMovements.ForeColor = Theme.TextSecondary;

            Theme.StyleSecondaryButton(btnShow);
            Theme.StylePrimaryButton(btnRecordMovement);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleGrid(dgvMovements);
        }

        private void LoadProductFilter()
        {
            _loadingFilters = true;
            cmbProduct.Items.Clear();
            cmbProduct.Items.Add(new Product { Id = 0, Sku = "ALL", Name = "Semua Produk" });

            int selectedIndex = 0;
            List<Product> products = _productController.GetAll();
            for (int i = 0; i < products.Count; i++)
            {
                cmbProduct.Items.Add(products[i]);
                if (_preselectedProductId > 0 && products[i].Id == _preselectedProductId)
                {
                    selectedIndex = i + 1;
                }
            }

            cmbProduct.SelectedIndex = selectedIndex;
            _loadingFilters = false;
        }

        private void LoadMovements()
        {
            Product selectedProd = cmbProduct.SelectedItem as Product;
            int productId = selectedProd != null ? selectedProd.Id : 0;
            string typeFilter = cmbType.SelectedItem != null ? cmbType.SelectedItem.ToString() : "Semua";

            List<StockMovement> movements = _movementController.GetAll(productId, typeFilter, dtpFrom.Value, dtpTo.Value);
            dgvMovements.Rows.Clear();

            foreach (StockMovement m in movements)
            {
                string qtyText = m.Qty > 0 ? "+" + m.Qty : m.Qty.ToString();
                string buyText = m.BuyPrice > 0 ? Theme.FormatRupiah(m.BuyPrice) : "-";
                string noteText = productId == 0 && !string.IsNullOrEmpty(m.ProductName)
                    ? string.Format("[{0}] {1}", m.ProductName, m.Notes)
                    : m.Notes;

                dgvMovements.Rows.Add(
                    m.MovementDate.ToString("dd/MM/yyyy HH:mm"),
                    m.MovementType,
                    qtyText,
                    buyText,
                    m.StockAfter,
                    string.IsNullOrWhiteSpace(m.RefInvoice) ? "-" : m.RefInvoice,
                    m.StaffName,
                    noteText);
            }

            if (productId > 0)
            {
                Product latest = _productController.GetById(productId);
                lblCurrentStock.Text = latest != null
                    ? string.Format("Stok Saat Ini ({0}): {1} pcs", latest.Name, latest.Stock)
                    : "Stok Saat Ini: -";
            }
            else
            {
                lblCurrentStock.Text = "Menampilkan semua produk";
            }

            lblTotalMovements.Text = string.Format("Total: {0} mutasi", movements.Count);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawCardBorder(sender, e);
        }

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Theme.DrawBottomBorder(sender, e);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            LoadMovements();
        }

        private void btnRecordMovement_Click(object sender, EventArgs e)
        {
            Product selectedProd = cmbProduct.SelectedItem as Product;
            int productId = selectedProd != null ? selectedProd.Id : 0;

            using (FrmStockMovementEntry form = new FrmStockMovementEntry(productId, _currentUser))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    int currentSelectedId = productId;
                    LoadProductFilter();
                    if (currentSelectedId > 0)
                    {
                        for (int i = 0; i < cmbProduct.Items.Count; i++)
                        {
                            Product p = cmbProduct.Items[i] as Product;
                            if (p != null && p.Id == currentSelectedId)
                            {
                                cmbProduct.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                    LoadMovements();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProductFilter();
            LoadMovements();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loadingFilters) LoadMovements();
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_loadingFilters) LoadMovements();
        }
    }
}
