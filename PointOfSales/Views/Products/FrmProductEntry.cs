using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Products
{
    public partial class FrmProductEntry : Form
    {
        private readonly ProductController _productController = new ProductController();
        private readonly CategoryController _categoryController = new CategoryController();
        private readonly Product _product;

        public FrmProductEntry() : this(null)
        {
        }

        public FrmProductEntry(Product product)
        {
            InitializeComponent();
            ApplyTheme();
            _product = product ?? new Product { IsActive = true, MinStock = 5 };
            LoadCategories();
            PopulateFields();
            txtSku.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    txtName.Focus();
                }
            };
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelPreviewCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            txtCurrentStock.BackColor = Theme.SurfaceMuted;
            txtImagePath.BackColor = Theme.SurfaceMuted;
            picPreview.BackColor = Theme.Background;

            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnCancel);
            Theme.StyleSecondaryButton(btnChooseImage);
            Theme.StyleDangerButton(btnClearImage);
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            List<Category> categories = _categoryController.GetAll();
            foreach (Category cat in categories)
            {
                cmbCategory.Items.Add(cat);
            }
            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        private void PopulateFields()
        {
            if (_product.Id > 0)
            {
                lblHeaderTitle.Text = "Ubah Data Produk";
                txtSku.Text = _product.Sku;
                txtName.Text = _product.Name;
                numBuyPrice.Value = Math.Min(numBuyPrice.Maximum, Math.Max(numBuyPrice.Minimum, _product.BuyPrice));
                numSellPrice.Value = Math.Min(numSellPrice.Maximum, Math.Max(numSellPrice.Minimum, _product.SellPrice));
                txtCurrentStock.Text = _product.Stock + " pcs (Diubah via Kartu Stok)";
                numMinStock.Value = Math.Min(numMinStock.Maximum, Math.Max(numMinStock.Minimum, _product.MinStock));
                chkActive.Checked = _product.IsActive;
                txtImagePath.Text = _product.ImagePath;

                for (int i = 0; i < cmbCategory.Items.Count; i++)
                {
                    Category cat = cmbCategory.Items[i] as Category;
                    if (cat != null && cat.Id == _product.CategoryId)
                    {
                        cmbCategory.SelectedIndex = i;
                        break;
                    }
                }

                LoadPreviewImage(_product.ImagePath);
            }
            else
            {
                lblHeaderTitle.Text = "Tambah Produk Baru";
                txtCurrentStock.Text = "0 (Diubah via Kartu Stok)";
                chkActive.Checked = true;
                numMinStock.Value = 5;
            }
        }

        private void LoadPreviewImage(string path)
        {
            if (picPreview.Image != null)
            {
                picPreview.Image.Dispose();
                picPreview.Image = null;
            }

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return;
            }

            try
            {
                using (Image img = Image.FromFile(path))
                {
                    picPreview.Image = new Bitmap(img);
                }
            }
            catch
            {
                picPreview.Image = null;
            }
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

        private void picPreview_Paint(object sender, PaintEventArgs e)
        {
            if (picPreview.Image != null) return;

            using (Pen pen = new Pen(Theme.TextMuted, 1))
            {
                pen.DashStyle = DashStyle.Dash;
                e.Graphics.DrawRectangle(pen, 0, 0, picPreview.Width - 1, picPreview.Height - 1);
            }

            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            using (SolidBrush brush = new SolidBrush(Theme.TextMuted))
            {
                e.Graphics.DrawString(
                    "Preview Gambar Produk",
                    this.Font,
                    brush,
                    picPreview.ClientRectangle,
                    sf);
            }
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih Gambar Produk";
                ofd.Filter = "File Gambar|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    txtImagePath.Text = ofd.FileName;
                    LoadPreviewImage(ofd.FileName);
                }
            }
        }

        private void btnClearImage_Click(object sender, EventArgs e)
        {
            txtImagePath.Clear();
            LoadPreviewImage(null);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Category selectedCat = cmbCategory.SelectedItem as Category;
            if (selectedCat == null)
            {
                FrmNotification.ShowWarning(this, "Validasi Produk", "Kategori produk wajib dipilih.");
                return;
            }

            _product.Sku = txtSku.Text.Trim();
            _product.CategoryId = selectedCat.Id;
            _product.Name = txtName.Text.Trim();
            _product.BuyPrice = numBuyPrice.Value;
            _product.SellPrice = numSellPrice.Value;
            _product.MinStock = (int)numMinStock.Value;
            _product.ImagePath = txtImagePath.Text.Trim();
            _product.IsActive = chkActive.Checked;

            if (!_productController.Save(_product, out string error))
            {
                FrmNotification.ShowWarning(this, "Validasi Produk", error);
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
