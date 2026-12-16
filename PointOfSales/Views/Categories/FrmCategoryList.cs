using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Categories
{
    public partial class FrmCategoryList : Form
    {
        private readonly CategoryController _controller = new CategoryController();

        public FrmCategoryList()
        {
            InitializeComponent();
            ApplyTheme();
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadCategories();
                }
            };
            LoadCategories();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.Surface;
            panelToolbar.BackColor = Theme.Surface;
            panelGridCard.BackColor = Theme.Surface;
            panelStatusBar.BackColor = Theme.SurfaceMuted;

            lblHeaderTitle.ForeColor = Theme.TextPrimary;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblTotalCategories.ForeColor = Theme.TextSecondary;
            lblDeleteNote.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnAdd);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleDangerButton(btnDelete);
            Theme.StyleSecondaryButton(btnRefresh);
            Theme.StyleSecondaryButton(btnSearch);
            Theme.StyleGrid(dgvCategories);
        }

        private void LoadCategories()
        {
            List<Category> items = _controller.GetAll(txtSearch.Text);
            dgvCategories.Rows.Clear();

            foreach (Category item in items)
            {
                int idx = dgvCategories.Rows.Add(item.Id, item.Name, item.Description);
                dgvCategories.Rows[idx].Tag = item;
            }

            lblTotalCategories.Text = string.Format("Total: {0} kategori", items.Count);
        }

        private Category GetSelectedCategory()
        {
            if (dgvCategories.CurrentRow == null) return null;
            return dgvCategories.CurrentRow.Tag as Category;
        }

        private void EditSelectedCategory()
        {
            Category selected = GetSelectedCategory();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Kategori", "Silakan pilih kategori yang ingin diubah.");
                return;
            }

            using (FrmCategoryEntry form = new FrmCategoryEntry(selected))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadCategories();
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
            using (FrmCategoryEntry form = new FrmCategoryEntry())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadCategories();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedCategory();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Category selected = GetSelectedCategory();
            if (selected == null)
            {
                FrmNotification.ShowWarning(this, "Pilih Kategori", "Silakan pilih kategori yang ingin dihapus.");
                return;
            }

            if (!FrmConfirmDialog.ShowConfirm(
                this,
                "Hapus Kategori",
                string.Format("Apakah Anda yakin ingin menghapus kategori \"{0}\"?", selected.Name),
                "Hapus"))
            {
                return;
            }

            if (!_controller.Delete(selected.Id, out string error))
            {
                FrmNotification.ShowError(this, "Gagal Menghapus", error);
                return;
            }

            FrmNotification.ShowSuccess(this, "Berhasil", "Kategori berhasil dihapus.");
            LoadCategories();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCategories();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditSelectedCategory();
            }
        }
    }
}
