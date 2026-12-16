using System;
using System.Windows.Forms;
using PointOfSales.Controllers;
using PointOfSales.Models.Entity;
using PointOfSales.UI;
using PointOfSales.Views.Common;

namespace PointOfSales.Views.Users
{
    public partial class FrmUserEntry : Form
    {
        private readonly UserController _userController = new UserController();
        private readonly User _user;

        public FrmUserEntry() : this(null)
        {
        }

        public FrmUserEntry(User user)
        {
            InitializeComponent();
            ApplyTheme();
            _user = user ?? new User { Role = "Kasir", IsActive = true };
            PopulateFields();
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            panelHeader.BackColor = Theme.PrimarySoft;
            panelFormCard.BackColor = Theme.Surface;
            panelFooter.BackColor = Theme.Surface;

            lblHeaderTitle.ForeColor = Theme.PrimaryDark;
            lblHeaderSub.ForeColor = Theme.TextSecondary;
            lblPasswordHint.ForeColor = Theme.TextMuted;

            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnCancel);
        }

        private void PopulateFields()
        {
            if (_user.Id > 0)
            {
                lblHeaderTitle.Text = "Ubah Data Pengguna";
                txtUsername.Text = _user.Username;
                txtFullName.Text = _user.FullName;
                cmbRole.SelectedItem = _user.Role;
                chkActive.Checked = _user.IsActive;
                lblPasswordHint.Visible = true;
            }
            else
            {
                lblHeaderTitle.Text = "Tambah Pengguna Baru";
                cmbRole.SelectedIndex = 1;
                chkActive.Checked = true;
                lblPasswordHint.Visible = false;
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (!string.IsNullOrEmpty(password) || !string.IsNullOrEmpty(confirm))
            {
                if (password != confirm)
                {
                    FrmNotification.ShowWarning(this, "Validasi Password", "Password dan konfirmasi password tidak cocok.");
                    return;
                }
            }

            _user.Username = txtUsername.Text.Trim();
            _user.FullName = txtFullName.Text.Trim();
            _user.Role = cmbRole.SelectedItem != null ? cmbRole.SelectedItem.ToString() : "Kasir";
            _user.IsActive = chkActive.Checked;

            if (!_userController.Save(_user, password, out string error))
            {
                FrmNotification.ShowWarning(this, "Validasi Pengguna", error);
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
