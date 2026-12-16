using System;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Categories
{
    public partial class FrmCategoryEntry : Form
    {
        private readonly CategoryController _controller = new CategoryController();
        private readonly Category _category;

        public FrmCategoryEntry() : this(null)
        {
        }

        public FrmCategoryEntry(Category category)
        {
            InitializeComponent();
            ApplyTheme();
            _category = category ?? new Category();

            if (_category.Id > 0)
            {
                lblHeaderTitle.Text = "Ubah Kategori";
                txtName.Text = _category.Name;
                txtDescription.Text = _category.Description;
            }
            else
            {
                lblHeaderTitle.Text = "Tambah Kategori Baru";
            }
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;

            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnCancel);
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            _category.Name = txtName.Text.Trim();
            _category.Description = txtDescription.Text.Trim();

            if (!_controller.Save(_category, out string error))
            {
                FrmNotification.ShowWarning(this, "Validasi Kategori", error);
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
